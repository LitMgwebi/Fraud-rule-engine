package com.example.fraudflowproxy.Services;

import com.example.fraudflowproxy.Models.TransactionEvent;
import com.fasterxml.jackson.databind.ObjectMapper;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.stereotype.Service;

@Service
class TransactionsProcessor {
    private static final Logger log = LoggerFactory.getLogger(TransactionsProcessor.class);
    private final ObjectMapper objectMapper;

    public TransactionsProcessor(ObjectMapper objectMapper) {
        this.objectMapper = objectMapper;
    }

    public void process(String rawJson){
        try {
            TransactionEvent transactionEvent = objectMapper.readValue(rawJson, TransactionEvent.class);
            log.info("{}", transactionEvent.getTransactionId());
        }
        catch (Exception e) {
            log.error("Failed to process message: {}", e.getMessage());
        }
    }
}
