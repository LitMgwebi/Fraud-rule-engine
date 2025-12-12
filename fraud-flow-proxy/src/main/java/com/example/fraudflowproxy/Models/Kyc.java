package com.example.fraudflowproxy.Models;

import lombok.Data;
import lombok.NoArgsConstructor;
import lombok.AllArgsConstructor;

import java.time.Instant;

@Data
@NoArgsConstructor
@AllArgsConstructor
public class Kyc {
    private String level;
    private boolean verified;
    private Instant verifiedAt;
}