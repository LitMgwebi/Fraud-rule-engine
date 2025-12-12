package com.example.fraudflowproxy.Models;

import lombok.Data;
import lombok.NoArgsConstructor;
import lombok.AllArgsConstructor;

@Data
@NoArgsConstructor
@AllArgsConstructor
public class Cohort {
    private int stars;
    private double score;
    private ReasonBreakdown reasonBreakdown;
    private String computedAt; // or Instant
}
