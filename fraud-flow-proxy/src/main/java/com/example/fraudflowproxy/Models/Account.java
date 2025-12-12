package com.example.fraudflowproxy.Models;

import lombok.Data;
import lombok.NoArgsConstructor;
import lombok.AllArgsConstructor;

import java.math.BigDecimal;
import java.time.Instant;

@Data
@NoArgsConstructor
@AllArgsConstructor
public class Account {
    private String accountId;
    private String type;
    private String currency;
    private String status;
    private Instant openedAt;
    private BigDecimal balance;
    private String productCode;
}
