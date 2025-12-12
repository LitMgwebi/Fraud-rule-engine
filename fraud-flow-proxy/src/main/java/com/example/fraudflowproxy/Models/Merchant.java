package com.example.fraudflowproxy.Models;

import java.util.List;import lombok.AllArgsConstructor;
import lombok.Data;
import lombok.NoArgsConstructor;

@Data
@AllArgsConstructor
@NoArgsConstructor
public class Merchant {
    private String merchantId;
    private String name;
    private String category;
    private String city;
    private String country;
    private Double riskScore;
    private List<String> tags;
}
