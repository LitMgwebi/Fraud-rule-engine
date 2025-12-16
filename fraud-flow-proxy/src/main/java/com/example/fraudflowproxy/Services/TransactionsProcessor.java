package com.example.fraudflowproxy.Services;

import com.example.fraudflowproxy.Models.RuleInfo;
import com.example.fraudflowproxy.Models.Transaction;
import com.fasterxml.jackson.databind.ObjectMapper;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.kafka.core.KafkaTemplate;
import org.springframework.kafka.support.SendResult;
import org.springframework.stereotype.Service;
import org.springframework.util.concurrent.ListenableFuture;

import java.math.BigDecimal;
import java.time.Instant;
import java.util.HashMap;
import java.util.Map;
import java.util.concurrent.CompletionStage;

@Service
public class TransactionsProcessor {
    private static final Logger log = LoggerFactory.getLogger(TransactionsProcessor.class);

    private final ObjectMapper objectMapper;
    private final KafkaTemplate<String, String> kafkaTemplate;

    // topics (can be overridden via config / env)
    @Value("${app.topic.rule1}")
    private String topicRule1;

    @Value("${app.topic.rule2}")
    private String topicRule2;

    @Value("${app.topic.rule3}")
    private String topicRule3;

    @Value("${app.topic.dead-letter}")
    private String topicDeadLetter;

    public TransactionsProcessor(ObjectMapper objectMapper, KafkaTemplate<String, String> kafkaTemplate) {
        this.objectMapper = objectMapper;
        this.kafkaTemplate = kafkaTemplate;
    }

    public void process(String key, Transaction tx){
//        log.info("Processing transaction {} for account {}", tx.getTransactionId(), tx.getAccountId());

        // ===============================
        // RULE 1: High-Value Transaction
        // ===============================
        try {
            boolean flagRule1 = checkLowStarLargeTxn(tx);
            if (flagRule1) {
                String reason = String.format("Low-star (%d) and amount %s exceeds threshold (balance %s)",
                        tx.getCustomer().getCohort().getStars(),
                        tx.getAmount(),
                        tx.getAccount().getBalance());

                log.warn("[RULE:HIGH_VALUE_LOW_STAR] Transaction {} flagged: {}", tx.getTransactionId(), reason);

                RuleInfo rule = new RuleInfo(
                        "HIGH_VALUE_LOW_STAR",
                        1,
                        "HIGH",
                        "Low-star customer making high-value transaction"
                );

                routeTo(topicRule1, key, tx, rule, reason);
            }
        } catch (Exception ex) {
            log.error("Error evaluating Rule1 for {}: {}", tx.getTransactionId(), ex.getMessage(), ex);
            // optionally route to dead-letter for investigation
            routeInvalidToDeadLetter(key, tx, ex);
        }

        // ==============================================
        // RULE 2: Large Electronics Merchant Purchase
        // ==============================================
        try {
            if (tx.getMerchant() != null
                    && "ELECTRONICS".equalsIgnoreCase(tx.getMerchant().getCategory())
                    && tx.getAmount() != null
                    && tx.getAmount().compareTo(new BigDecimal("10000")) > 0) {

                String reason = String.format("Electronics purchase amount %s at merchant %s",
                        tx.getAmount(),
                        tx.getMerchant().getName());

                log.warn("[RULE:MERCHANT_ELECTRONICS] Transaction {} is large electronics purchase: {} at {}",
                        tx.getTransactionId(),
                        tx.getAmount(),
                        tx.getMerchant().getName());

                RuleInfo rule = new RuleInfo(
                        "MERCHANT_ELECTRONICS",
                        1,
                        "HIGH",
                        "Merchant making large electronics purchase"
                );
                routeTo(topicRule2, key, tx, rule, reason);
            }
        } catch (Exception ex) {
            log.error("Error evaluating Rule2 for {}: {}", tx.getTransactionId(), ex.getMessage(), ex);
        }

        // ============================================
        // RULE 3: High Merchant Risk Score
        // ============================================
        try {
            if (tx.getMerchant() != null
                    && tx.getMerchant().getRiskScore() != null
                    && tx.getMerchant().getRiskScore() > 0.8) {

                String reason = String.format("Merchant riskScore %s", tx.getMerchant().getRiskScore());
                log.warn("[RULE:MERCHANT_RISK] Merchant {} has high riskScore {} for transaction {}",
                        tx.getMerchant().getName(),
                        tx.getMerchant().getRiskScore(),
                        tx.getTransactionId());

                RuleInfo rule = new RuleInfo(
                        "MERCHANT_RISK",
                        1,
                        "HIGH",
                        "Merchant with high risk score"
                );
                routeTo(topicRule3, key, tx, rule, reason);
            }
        } catch (Exception ex) {
            log.error("Error evaluating Rule3 for {}: {}", tx.getTransactionId(), ex.getMessage(), ex);
        }
    }

    /**
     * Called when raw payload couldn't be deserialized / transaction couldn't be built.
     * Routes to dead-letter for inspection.
     */
    public void processInvalid(String key, String rawPayload, Exception ex) {
        log.warn("Invalid payload for key {}: {}", key, ex.getMessage());

        Map<String, Object> payload = new HashMap<>();
        payload.put("rawPayload", rawPayload);
        payload.put("error", ex.getMessage());
        payload.put("receivedAt", Instant.now().toString());

        try {
            String wrapper = objectMapper.writeValueAsString(payload);

            sendAsync(
                    topicDeadLetter,
                    key,
                    wrapper,
                    "Invalid payload routed to dead-letter topic (partition={}, offset={})",
                    "Failed to route invalid payload to dead-letter: {}"
            );

        } catch (Exception e) {
            log.error("Unable to serialize invalid payload wrapper: {}", e.getMessage(), e);
        }
    }

    private void routeInvalidToDeadLetter(String key, Transaction tx, Exception ex) {
        try {
            Map<String, Object> wrapper = new HashMap<>();
            wrapper.put("transactionId", tx != null ? tx.getTransactionId() : null);
            wrapper.put("transaction", tx);
            wrapper.put("error", ex.getMessage());
            wrapper.put("occurredAt", Instant.now().toString());

            String payload = objectMapper.writeValueAsString(wrapper);

            sendAsync(
                    topicDeadLetter,
                    key,
                    payload,
                    "Problem transaction routed to dead-letter (partition={}, offset={})",
                    "Failed to route problem transaction to dead-letter: {}"
            );

        } catch (Exception e) {
            log.error("Failed to serialize dead-letter wrapper: {}", e.getMessage(), e);
        }
    }

    /**
     * Builds a wrapper for the flagged transaction and publishes to the configured topic.
     * payload shape:
     * {
     *   "transaction": { ... },
     *   "rule": "HIGH_VALUE_LOW_STAR",
     *   "reason": "...",
     *   "flaggedAt": "2025-12-12T12:34:56Z"
     * }
     */
    private void routeTo(String topic, String key, Transaction tx, RuleInfo rule, String reason) {
        try {
            Map<String, Object> wrapper = new HashMap<>();
            wrapper.put("transaction", tx);
            wrapper.put("rule", rule);
            wrapper.put("reason", reason);
            wrapper.put("flaggedAt", Instant.now().toString());

            String payload = objectMapper.writeValueAsString(wrapper);

            sendAsync(
                    topic,
                    key,
                    payload,
                    "Transaction {} routed to {} (partition={}, offset={})",
                    "Failed to route transaction {} to {}: {}"
            );

        } catch (Exception e) {
            log.error(
                    "Unable to serialize routed transaction {} for rule {}: {}",
                    tx != null ? tx.getTransactionId() : "N/A",
                    rule,
                    e.getMessage(),
                    e
            );

            // last-resort safety net
            routeInvalidToDeadLetter(key, tx, e);
        }
    }

    private boolean checkLowStarLargeTxn(Transaction tx) {
        if (tx == null || tx.getCustomer() == null || tx.getCustomer().getCohort() == null || tx.getAccount() == null) {
            // insufficient enrichment — treat as not triggered (or choose to trigger for review)
            return false;
        }

        int stars = tx.getCustomer().getCohort().getStars();
        BigDecimal amount = tx.getAmount() == null ? BigDecimal.ZERO : tx.getAmount();
        BigDecimal balance = tx.getAccount().getBalance() == null ? BigDecimal.ZERO : tx.getAccount().getBalance();

        // relative threshold: more than 50% of balance
        BigDecimal relativeThreshold = balance.multiply(BigDecimal.valueOf(0.5));

        // absolute minimum threshold to avoid tiny-balance noise (e.g., 5,000)
        BigDecimal absoluteFloor = BigDecimal.valueOf(5_000);

        BigDecimal threshold = relativeThreshold.max(absoluteFloor);

        // define low-star as stars <= 1
        boolean lowStar = stars <= 1;

        return lowStar && amount.compareTo(threshold) > 0;
    }

    private void sendAsync(
            String topic,
            String key,
            String payload,
            String successMessage,
            String failureMessage
    ) {
        Object result = kafkaTemplate.send(topic, key, payload);

        // Case 1: Spring Kafka ListenableFuture
        if (result instanceof ListenableFuture<?> lf) {
            @SuppressWarnings("unchecked")
            ListenableFuture<SendResult<String, String>> future =
                    (ListenableFuture<SendResult<String, String>>) lf;

            future.addCallback(
                    sendResult -> log.info(
                            "Kafka ACK confirmed → topic={}, partition={}, offset={}",
                            topic,
                            sendResult.getRecordMetadata().partition(),
                            sendResult.getRecordMetadata().offset()
                    ),
                    ex -> log.error(
                            "Kafka send FAILED → topic={}, reason={}",
                            topic,
                            ex.getMessage(),
                            ex
                    )
            );
            return;
        }

        // Case 2: CompletableFuture / CompletionStage (Spring Kafka 3.x path)
        if (result instanceof CompletionStage<?> cs) {
            cs.whenComplete((sendResult, throwable) -> {
                if (throwable != null) {
                    log.error(
                            "Kafka send FAILED → topic={}, reason={}",
                            topic,
                            throwable.getMessage(),
                            throwable
                    );
                } else {
                    log.info(
                            "Kafka send completed → topic={} (no metadata available)",
                            topic
                    );
                }
            });
            return;
        }

        // Case 3: Unexpected type (very defensive)
        log.error(
                "KafkaTemplate.send returned unsupported type {} for topic {}",
                result == null ? "null" : result.getClass().getName(),
                topic
        );
    }
}