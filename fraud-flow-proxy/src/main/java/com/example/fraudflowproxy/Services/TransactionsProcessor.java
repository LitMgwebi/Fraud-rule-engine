package com.example.fraudflowproxy.Services;

import com.example.fraudflowproxy.Models.Transaction;
import com.fasterxml.jackson.databind.ObjectMapper;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.kafka.core.KafkaTemplate;
import org.springframework.stereotype.Service;

import java.math.BigDecimal;

@Service
class TransactionsProcessor {
    private static final Logger log = LoggerFactory.getLogger(TransactionsProcessor.class);
    private final ObjectMapper objectMapper;
    private final KafkaTemplate<String,String> kafkaTemplate; // to route flagged messages

    public TransactionsProcessor(ObjectMapper objectMapper, KafkaTemplate<String,String> kafkaTemplate) {
        this.objectMapper = objectMapper;
        this.kafkaTemplate = kafkaTemplate;
    }

    public void process(String key, Transaction tx){
        log.info("Processing transaction {} for account {}", tx.getTransactionId(), tx.getAccountId());

        // ===============================
        // RULE 1: High-Value Transaction
        // ===============================
        try {
            boolean flagRule1 = checkLowStarLargeTxn(tx);
            if (flagRule1) {
                log.warn("[RULE:HIGH_VALUE_LOW_STAR] Transaction {} (customer stars: {}, amount: {}, accountBalance: {})",
                        tx.getTransactionId(),
                        tx.getCustomer() != null && tx.getCustomer().getCohort() != null ? tx.getCustomer().getCohort().getStars() : "N/A",
                        tx.getAmount(),
                        tx.getAccount() != null ? tx.getAccount().getBalance() : "N/A");
                // for now just log — later route to kafka with reason
            }
        } catch (Exception ex) {
            log.error("Error evaluating Rule1 for {}: {}", tx.getTransactionId(), ex.getMessage());
        }

        // ==============================================
        // RULE 2: Large Electronics Merchant Purchase
        // ==============================================
        if (tx.getMerchant() != null
                && "ELECTRONICS".equalsIgnoreCase(tx.getMerchant().getCategory())
                && tx.getAmount().compareTo(new BigDecimal("10000")) > 0) {

            log.warn("[RULE:MERCHANT_ELECTRONICS] Transaction {} is large electronics purchase: {} at {}",
                    tx.getTransactionId(),
                    tx.getAmount(),
                    tx.getMerchant().getName());
        }

        // ============================================
        // RULE 3: High Merchant Risk Score
        // ============================================
        if (tx.getMerchant() != null
                && tx.getMerchant().getRiskScore() != null
                && tx.getMerchant().getRiskScore() > 0.8) {

            log.warn("[RULE:MERCHANT_RISK] Merchant {} has high riskScore {} for transaction {}",
                    tx.getMerchant().getName(),
                    tx.getMerchant().getRiskScore(),
                    tx.getTransactionId());
        }
    }

    public void processInvalid(String key, String rawPayload, Exception ex) {
        log.warn("Invalid payload for key {}: {}", key, ex.getMessage());
        // route to dead-letter topic or persist for inspection
    }
    private boolean checkLowStarLargeTxn(Transaction tx) {
        if (tx.getCustomer() == null || tx.getCustomer().getCohort() == null || tx.getAccount() == null) {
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

    private void routeTo(String topic, String payload, String reason) {
        // add header or wrapper with reason if needed
//        kafkaTemplate.send(topic, payload);
        log.warn("Routed to {} because {}", topic, reason);
    }
}
