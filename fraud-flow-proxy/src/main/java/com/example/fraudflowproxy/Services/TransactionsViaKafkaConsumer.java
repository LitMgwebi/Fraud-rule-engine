package com.example.fraudflowproxy.Services;

import org.apache.kafka.clients.consumer.ConsumerRecord;
import org.springframework.context.annotation.Profile;
import org.springframework.kafka.annotation.KafkaListener;
import org.springframework.stereotype.Component;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;

@Component
@Profile("kafka-consumer")
class TransactionsViaKafkaConsumer {
    private static final Logger log = LoggerFactory.getLogger(TransactionsViaKafkaConsumer.class);
    private final TransactionsProcessor transactionsProcessor;

    public TransactionsViaKafkaConsumer(TransactionsProcessor transactionsProcessor) {
        this.transactionsProcessor = transactionsProcessor;
    }

    @KafkaListener(topics = "${spring.kafka.topic.name}", groupId = "${spring.kafka.consumer.group-id}")
    public void consume(ConsumerRecord<String, String> record) {
        log.debug("Received record: {}", record.value());
        String payload = record.value();
        log.info("Received message: {}", payload);
//        transactionsProcessor.process(payload);
    }
}
