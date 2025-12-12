package com.example.fraudflowproxy.Models;

import lombok.AllArgsConstructor;
import lombok.Data;
import lombok.NoArgsConstructor;

import java.math.BigDecimal;
import java.time.Instant;

@Data
@NoArgsConstructor
@AllArgsConstructor
public class Transaction {
    private String transactionId;   // JSON uses "txn-####"
    private String accountId;
    private String customerId;
    private BigDecimal amount;
    private String currency;
    private Instant timestamp;
    private Merchant merchant;
    private Normalized normalized;
    private Customer customer;
    private Account account;
    private Object rawPayload;
    private String origin;
    private Enrichment enrichment;
    private Audit audit;
}