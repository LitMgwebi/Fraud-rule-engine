# Fraud Rule Engine

## Overview

The **Fraud Rule Engine** is an event-driven backend system that processes transaction events and flags potentially fraudulent activity using independent fraud rules.

The system is intentionally designed to resemble a **production-grade microservices architecture**, using Kafka for asynchronous event processing, centralized configuration via Spring Cloud Config, and a mix of **Spring Boot and .NET 8 services** to reflect real-world enterprise environments.

This project was implemented in response to a real-world technical brief and prioritises correctness, resilience, and architectural clarity.

---

## What the System Does

1. Transactions enter the system via a central **Fraud Flow Proxy**
2. Transactions are published to **Kafka**
3. Independent rule services consume events
4. Each rule evaluates transactions based on configurable criteria
5. Flagged transactions are persisted and exposed via APIs

Each fraud rule is implemented as its own service, allowing the system to scale and evolve without tight coupling.

---

## Architecture Overview

- Event-driven communication using Kafka
- Independent microservices per fraud rule
- Per-service databases (PostgreSQL)
- Centralized configuration (Spring Cloud Config)
- Containerized deployment using Docker

The system is designed to tolerate infrastructure startup delays, mirroring real production environments.

---
## Transaction Ingestion

The system currently ingests transactions from a static `transactions.json` file located in the repository root. This provides a simple and repeatable way to exercise the fraud rules during development.

The architecture is designed to support **Kafka-based streaming ingestion** as a future enhancement. The Fraud Flow Proxy already contains the necessary wiring to publish transactions to Kafka, which can be enabled through configuration without changes to core logic.


---
## Services

### Infrastructure
- Apache Kafka
- Zookeeper
- PostgreSQL

### Platform
- **Config Server (Spring Boot)**  
  Centralized configuration using Spring Cloud Config (native file backend).

### Application Services
- **Fraud Flow Proxy (Spring Boot)**  
  Entry point for transactions and routing logic.

- **High Value Service (.NET 8)**  
  Flags unusually large transactions based on configurable thresholds.

- **Large Electronics Service (.NET 8)**  
  Flags suspicious electronics-related transactions.

Each service is independently deployable and owns its own data.

---

## Tech Stack

### Backend
- Java 21 (Spring Boot, Spring Kafka, Spring Cloud Config)
- .NET 8 (ASP.NET Core, Entity Framework Core, Confluent.Kafka)

### Infrastructure
- Apache Kafka
- PostgreSQL

### Containerization
- Docker
- Docker Compose (v1 – `docker-compose`)

---

> .NET services are **pre-published**, so users do not need the .NET SDK to run the system.

> Java services are **built as JARs inside the container** during the Docker build.

---

## Running the System on Local Machine

### Prerequisites

- Docker
- Docker Compose (v1 – `docker-compose`)
- Unix-based shell (macOS / Linux)

### Available Profiles

- `infra` - Kafka, Zookeeper, PostgreSQL databases
- `config` - Config Server
- `proxy` - Fraud Flow Proxy 
- `apps` - Rule services

### Make the run script executable

From the repository root (Make sure to run each command on its own terminal) :

```bash
chmod +x run.sh
```

### Start Infrastructure

```bash
./run.sh infra
```
Starts Kafka, Zookeeper, and the databases.
Allow Kafka ~60-180 seconds to stabilise before starting the next stage.

### Start Config Server

```bash
./run.sh config
```
Starts centralized configuration management.
Allow ~60-180 seconds for the config server to stabilise before starting the next stage.

### Start Proxy

```bash
./run.sh proxy
```
Starts the Fraud Flow Proxy. 
Allow ~60-180 seconds for the proxy to stabilise before starting the next stage.

### Start Rule Services

```bash
./run.sh apps
```
Starts the Fraud Flow Rule services.
Allow ~30-120 seconds for the proxy to stabilise before starting the next stage.

---

## Accessing the Services

Once all services are running, you can access them as follows:

### Fraud Flow Proxy
- URL: `http://localhost:8020`

### High Value Service
- Swagger UI: `http://localhost:8010/swagger`

### Large Electronics Service
- Swagger UI: `http://localhost:8030/swagger`
