package com.example.fraudflowproxy.Models;
import lombok.Data;
import lombok.NoArgsConstructor;
import lombok.AllArgsConstructor;

import java.time.Instant;

@Data
@NoArgsConstructor
@AllArgsConstructor
public class Lifecycle {
    private Instant createdAt;
    private String status;
    private Instant lastSeen;
}