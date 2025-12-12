package com.example.fraudflowproxy.Models;

import lombok.Data;
import lombok.NoArgsConstructor;
import lombok.AllArgsConstructor;

import java.time.Instant;

@Data
@NoArgsConstructor
@AllArgsConstructor
public class Audit {
    private String processedBy;
    private Instant processedAt;
}
