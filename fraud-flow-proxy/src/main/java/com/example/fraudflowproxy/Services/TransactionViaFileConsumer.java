package com.example.fraudflowproxy.Services;

import com.example.fraudflowproxy.Models.Transaction;
import com.fasterxml.jackson.databind.JsonNode;
import com.fasterxml.jackson.databind.ObjectMapper;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.boot.CommandLineRunner;
import org.springframework.context.annotation.Profile;
import org.springframework.core.env.Environment;
import org.springframework.kafka.core.KafkaTemplate;
import org.springframework.stereotype.Component;

import java.io.InputStream;
@Component
@Profile("file-producer")
class TransactionViaFileConsumer implements CommandLineRunner {

    private static final Logger log = LoggerFactory.getLogger(TransactionViaFileConsumer.class);
    private final TransactionsProcessor processor;
    private final ObjectMapper mapper;
    private final Environment env;

    public TransactionViaFileConsumer(TransactionsProcessor processor,
                                      ObjectMapper mapper,
                                      Environment env) {
        this.processor = processor;
        this.mapper = mapper;
        this.env = env;
    }

    @Override
    public void run(String... args) throws Exception {
        log.info("Starting to consume transactions from file");
        String fileOnClasspath = env.getProperty("app.file.classpath", "transactions_1000.json");
        long rateMs = Long.parseLong(env.getProperty("app.file.rate-ms", "0"));

        try (InputStream is = getClass().getClassLoader().getResourceAsStream(fileOnClasspath)) {
            if (is == null) {
                log.error("File not found on classpath: {}", fileOnClasspath);
                return;
            }
            JsonNode root = mapper.readTree(is);

            if (root.isArray()) {
                for (JsonNode node : root) {
                    String key = node.path("transactionId").asText(null);
                    String payload = mapper.writeValueAsString(node);

                    try {
                        Transaction tx = mapper.readValue(payload, Transaction.class);
                        processor.process(key, tx); // send typed object to processor
                    } catch (Exception ex) {
                        log.error("Failed to parse transaction {}: {}", key, ex.getMessage(), ex);
                        // optional: send to dead-letter handler or processor.processInvalid(...)
                        processor.processInvalid(key, payload, ex);
                    }

                    if (rateMs > 0) Thread.sleep(rateMs);
                }
            } else {
                log.error("Expected JSON array for file producer");
            }
        }
        log.info("Finished consuming transactions file");
    }
}
