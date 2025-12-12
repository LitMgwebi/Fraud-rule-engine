package com.example.fraudflowproxy.Models;

import lombok.AllArgsConstructor;
import lombok.Data;
import lombok.NoArgsConstructor;

@Data
@NoArgsConstructor
@AllArgsConstructor
public class Customer {
    private String customerId;
    private String firstName;
    private String lastName;
    private String dateOfBirth; // yyyy-MM-dd (or convert to LocalDate)
    private String country;
    private String email;
    private String phone;
    private Kyc kyc;
    private Cohort cohort;
    private Lifecycle lifecycle;
}