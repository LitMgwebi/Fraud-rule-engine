package com.example.fraudflowproxy.Models;

import lombok.AllArgsConstructor;
import lombok.Data;
import lombok.NoArgsConstructor;

import java.math.BigDecimal;
import java.time.Instant;

@Data
@AllArgsConstructor
@NoArgsConstructor
public class TransactionEvent {
    private Long transactionId;
    private String accountId;
    private String customerId;
    private BigDecimal amount;
    private String currency;
    private Instant timestamp;
    private Merchant merchant;
}
