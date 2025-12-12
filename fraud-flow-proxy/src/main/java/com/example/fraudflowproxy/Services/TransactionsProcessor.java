package com.example.fraudflowproxy.Services;

import com.example.fraudflowproxy.Models.Transaction;
import com.fasterxml.jackson.databind.ObjectMapper;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.kafka.core.KafkaTemplate;
import org.springframework.stereotype.Service;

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
        // now you can access tx.getTransactionId(), tx.getAmount(), tx.getMerchant(), etc.
        log.info("Processing transaction {} for account {}", tx.getTransactionId(), tx.getAccountId());
        // ... rule checks and routing
    }

    public void processInvalid(String key, String rawPayload, Exception ex) {
        log.warn("Invalid payload for key {}: {}", key, ex.getMessage());
        // route to dead-letter topic or persist for inspection
    }

    private void routeTo(String topic, String payload, String reason) {
        // add header or wrapper with reason if needed
//        kafkaTemplate.send(topic, payload);
        log.warn("Routed to {} because {}", topic, reason);
    }
}
