package com.example.fraudflowproxy.Models;
import lombok.Data;
import lombok.NoArgsConstructor;
import lombok.AllArgsConstructor;

@Data
@NoArgsConstructor
@AllArgsConstructor
public class ReasonBreakdown {
    private double transactionFrequency;
    private double shareOfWallet;
    private double recentAvgTxn;
}