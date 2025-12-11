package com.example.fraudflowproxy.Services;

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
    private final KafkaTemplate<String, String> kafkaTemplate;
    private final ObjectMapper mapper;
    private final Environment env;

    public TransactionViaFileConsumer(KafkaTemplate<String, String> kafkaTemplate,
                                      ObjectMapper mapper,
                                      Environment env) {
        this.kafkaTemplate = kafkaTemplate;
        this.mapper = mapper;
        this.env = env;
    }

    @Override
    public void run(String... args) throws Exception {
        String fileOnClasspath = env.getProperty("app.file.classpath", "transactions_1000.json");
        String topic = env.getProperty("app.topic", "transactions");
        long rateMs = Long.parseLong(env.getProperty("app.file.rate-ms", "0"));

        log.info("Starting to produce transactions in {} ms", rateMs);
        try (InputStream is = getClass().getClassLoader().getResourceAsStream(fileOnClasspath)) {
            if (is == null) {
                log.error("File not found on classpath: {}", fileOnClasspath);
                return;
            }
            JsonNode root = mapper.readTree(is);
            log.info("Root node is: {}", root);
            if (root.isArray()) {
                log.info("Found transactions in {} ms", rateMs);
                for (JsonNode node : root) {
                    String key = node.path("transactionId").asText(null);
                    String payload = mapper.writeValueAsString(node);
                    kafkaTemplate.send(topic, key, payload);
                    if (rateMs > 0) Thread.sleep(rateMs);
                }
            } else {
                // If it's NDJSON or single object, handle accordingly (here assume array)
                log.error("Expected JSON array for file producer");
            }
        }
        log.info("Finished publishing file to Kafka topic: {}", topic);
    }
}
