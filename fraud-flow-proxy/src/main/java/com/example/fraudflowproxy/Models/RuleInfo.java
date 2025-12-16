package com.example.fraudflowproxy.Models;

import lombok.AllArgsConstructor;
import lombok.Data;
import lombok.NoArgsConstructor;

@Data
@NoArgsConstructor
@AllArgsConstructor
public class RuleInfo {
    private String ruleId;
    private int ruleVersion;
    private String severity;
    private String description;

}
