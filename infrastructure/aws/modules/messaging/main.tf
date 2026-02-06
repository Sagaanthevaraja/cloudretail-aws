# Messaging Module for CloudRetail
# Implements: Requirement 2 (Event-driven architecture), Requirement 4 (Real-Time Data)

variable "name_prefix" {
  type = string
}

variable "environment" {
  type = string
}

# SNS Topics for event-driven architecture
resource "aws_sns_topic" "order_events" {
  name = "${var.name_prefix}-order-events"

  # Enable server-side encryption
  kms_master_key_id = aws_kms_key.messaging.id

  tags = {
    Name = "${var.name_prefix}-order-events"
  }
}

resource "aws_sns_topic" "cart_events" {
  name = "${var.name_prefix}-cart-events"

  kms_master_key_id = aws_kms_key.messaging.id

  tags = {
    Name = "${var.name_prefix}-cart-events"
  }
}

resource "aws_sns_topic" "fulfillment_events" {
  name = "${var.name_prefix}-fulfillment-events"

  kms_master_key_id = aws_kms_key.messaging.id

  tags = {
    Name = "${var.name_prefix}-fulfillment-events"
  }
}

resource "aws_sns_topic" "inventory_events" {
  name = "${var.name_prefix}-inventory-events"

  kms_master_key_id = aws_kms_key.messaging.id

  tags = {
    Name = "${var.name_prefix}-inventory-events"
  }
}

# SQS Queues with Dead Letter Queues for reliability
resource "aws_sqs_queue" "order_events" {
  name                       = "${var.name_prefix}-order-events"
  visibility_timeout_seconds = 180
  message_retention_seconds  = 1209600  # 14 days
  receive_wait_time_seconds  = 10       # Long polling

  # Enable encryption
  kms_master_key_id = aws_kms_key.messaging.id

  # Dead letter queue
  redrive_policy = jsonencode({
    deadLetterTargetArn = aws_sqs_queue.order_events_dlq.arn
    maxReceiveCount     = 3
  })

  tags = {
    Name = "${var.name_prefix}-order-events"
  }
}

resource "aws_sqs_queue" "order_events_dlq" {
  name                      = "${var.name_prefix}-order-events-dlq"
  message_retention_seconds = 1209600

  kms_master_key_id = aws_kms_key.messaging.id

  tags = {
    Name = "${var.name_prefix}-order-events-dlq"
  }
}

resource "aws_sqs_queue" "cart_events" {
  name                       = "${var.name_prefix}-cart-events"
  visibility_timeout_seconds = 180
  message_retention_seconds  = 1209600
  receive_wait_time_seconds  = 10

  kms_master_key_id = aws_kms_key.messaging.id

  redrive_policy = jsonencode({
    deadLetterTargetArn = aws_sqs_queue.cart_events_dlq.arn
    maxReceiveCount     = 3
  })

  tags = {
    Name = "${var.name_prefix}-cart-events"
  }
}

resource "aws_sqs_queue" "cart_events_dlq" {
  name                      = "${var.name_prefix}-cart-events-dlq"
  message_retention_seconds = 1209600

  kms_master_key_id = aws_kms_key.messaging.id

  tags = {
    Name = "${var.name_prefix}-cart-events-dlq"
  }
}

resource "aws_sqs_queue" "fulfillment_events" {
  name                       = "${var.name_prefix}-fulfillment-events"
  visibility_timeout_seconds = 180
  message_retention_seconds  = 1209600
  receive_wait_time_seconds  = 10

  kms_master_key_id = aws_kms_key.messaging.id

  redrive_policy = jsonencode({
    deadLetterTargetArn = aws_sqs_queue.fulfillment_events_dlq.arn
    maxReceiveCount     = 3
  })

  tags = {
    Name = "${var.name_prefix}-fulfillment-events"
  }
}

resource "aws_sqs_queue" "fulfillment_events_dlq" {
  name                      = "${var.name_prefix}-fulfillment-events-dlq"
  message_retention_seconds = 1209600

  kms_master_key_id = aws_kms_key.messaging.id

  tags = {
    Name = "${var.name_prefix}-fulfillment-events-dlq"
  }
}

# SNS to SQS subscriptions
resource "aws_sns_topic_subscription" "order_events_sqs" {
  topic_arn = aws_sns_topic.order_events.arn
  protocol  = "sqs"
  endpoint  = aws_sqs_queue.order_events.arn

  raw_message_delivery = true
}

resource "aws_sns_topic_subscription" "cart_events_sqs" {
  topic_arn = aws_sns_topic.cart_events.arn
  protocol  = "sqs"
  endpoint  = aws_sqs_queue.cart_events.arn

  raw_message_delivery = true
}

resource "aws_sns_topic_subscription" "fulfillment_events_sqs" {
  topic_arn = aws_sns_topic.fulfillment_events.arn
  protocol  = "sqs"
  endpoint  = aws_sqs_queue.fulfillment_events.arn

  raw_message_delivery = true
}

# SQS Queue Policies to allow SNS
resource "aws_sqs_queue_policy" "order_events" {
  queue_url = aws_sqs_queue.order_events.id

  policy = jsonencode({
    Version = "2012-10-17"
    Statement = [{
      Effect    = "Allow"
      Principal = { Service = "sns.amazonaws.com" }
      Action    = "sqs:SendMessage"
      Resource  = aws_sqs_queue.order_events.arn
      Condition = {
        ArnEquals = {
          "aws:SourceArn" = aws_sns_topic.order_events.arn
        }
      }
    }]
  })
}

resource "aws_sqs_queue_policy" "cart_events" {
  queue_url = aws_sqs_queue.cart_events.id

  policy = jsonencode({
    Version = "2012-10-17"
    Statement = [{
      Effect    = "Allow"
      Principal = { Service = "sns.amazonaws.com" }
      Action    = "sqs:SendMessage"
      Resource  = aws_sqs_queue.cart_events.arn
      Condition = {
        ArnEquals = {
          "aws:SourceArn" = aws_sns_topic.cart_events.arn
        }
      }
    }]
  })
}

resource "aws_sqs_queue_policy" "fulfillment_events" {
  queue_url = aws_sqs_queue.fulfillment_events.id

  policy = jsonencode({
    Version = "2012-10-17"
    Statement = [{
      Effect    = "Allow"
      Principal = { Service = "sns.amazonaws.com" }
      Action    = "sqs:SendMessage"
      Resource  = aws_sqs_queue.fulfillment_events.arn
      Condition = {
        ArnEquals = {
          "aws:SourceArn" = aws_sns_topic.fulfillment_events.arn
        }
      }
    }]
  })
}

# EventBridge for scheduled events and cross-service orchestration
resource "aws_cloudwatch_event_bus" "main" {
  name = "${var.name_prefix}-events"

  tags = {
    Name = "${var.name_prefix}-events"
  }
}

# Scheduled rule for daily reports
resource "aws_cloudwatch_event_rule" "daily_reports" {
  name                = "${var.name_prefix}-daily-reports"
  description         = "Trigger daily report generation"
  schedule_expression = "cron(0 2 * * ? *)"  # 2 AM UTC daily
  event_bus_name      = aws_cloudwatch_event_bus.main.name

  tags = {
    Name = "${var.name_prefix}-daily-reports"
  }
}

# Scheduled rule for abandoned cart reminders
resource "aws_cloudwatch_event_rule" "abandoned_cart_check" {
  name                = "${var.name_prefix}-abandoned-cart-check"
  description         = "Check for abandoned carts every hour"
  schedule_expression = "rate(1 hour)"
  event_bus_name      = aws_cloudwatch_event_bus.main.name

  tags = {
    Name = "${var.name_prefix}-abandoned-cart-check"
  }
}

# Scheduled rule for cart cleanup
resource "aws_cloudwatch_event_rule" "cart_cleanup" {
  name                = "${var.name_prefix}-cart-cleanup"
  description         = "Clean up old carts daily"
  schedule_expression = "cron(0 3 * * ? *)"  # 3 AM UTC daily
  event_bus_name      = aws_cloudwatch_event_bus.main.name

  tags = {
    Name = "${var.name_prefix}-cart-cleanup"
  }
}

# KMS Key for message encryption
resource "aws_kms_key" "messaging" {
  description             = "KMS key for messaging encryption"
  deletion_window_in_days = 7
  enable_key_rotation     = true

  policy = jsonencode({
    Version = "2012-10-17"
    Statement = [
      {
        Sid    = "Enable IAM User Permissions"
        Effect = "Allow"
        Principal = {
          AWS = "arn:aws:iam::${data.aws_caller_identity.current.account_id}:root"
        }
        Action   = "kms:*"
        Resource = "*"
      },
      {
        Sid    = "Allow SNS to use the key"
        Effect = "Allow"
        Principal = {
          Service = "sns.amazonaws.com"
        }
        Action = [
          "kms:Decrypt",
          "kms:GenerateDataKey*"
        ]
        Resource = "*"
      },
      {
        Sid    = "Allow SQS to use the key"
        Effect = "Allow"
        Principal = {
          Service = "sqs.amazonaws.com"
        }
        Action = [
          "kms:Decrypt",
          "kms:GenerateDataKey*"
        ]
        Resource = "*"
      }
    ]
  })

  tags = {
    Name = "${var.name_prefix}-messaging-kms"
  }
}

resource "aws_kms_alias" "messaging" {
  name          = "alias/${var.name_prefix}-messaging"
  target_key_id = aws_kms_key.messaging.key_id
}

data "aws_caller_identity" "current" {}

# CloudWatch Alarms for SQS monitoring
resource "aws_cloudwatch_metric_alarm" "order_queue_depth" {
  alarm_name          = "${var.name_prefix}-order-queue-depth"
  comparison_operator = "GreaterThanThreshold"
  evaluation_periods  = 2
  metric_name         = "ApproximateNumberOfMessagesVisible"
  namespace           = "AWS/SQS"
  period              = 300
  statistic           = "Average"
  threshold           = 100
  alarm_description   = "Order queue depth is too high"

  dimensions = {
    QueueName = aws_sqs_queue.order_events.name
  }
}

resource "aws_cloudwatch_metric_alarm" "dlq_messages" {
  alarm_name          = "${var.name_prefix}-dlq-messages"
  comparison_operator = "GreaterThanThreshold"
  evaluation_periods  = 1
  metric_name         = "ApproximateNumberOfMessagesVisible"
  namespace           = "AWS/SQS"
  period              = 300
  statistic           = "Sum"
  threshold           = 0
  alarm_description   = "Messages in dead letter queue"

  dimensions = {
    QueueName = aws_sqs_queue.order_events_dlq.name
  }
}

# Outputs
output "order_events_topic_arn" {
  value = aws_sns_topic.order_events.arn
}

output "cart_events_topic_arn" {
  value = aws_sns_topic.cart_events.arn
}

output "fulfillment_events_topic_arn" {
  value = aws_sns_topic.fulfillment_events.arn
}

output "order_events_queue_url" {
  value = aws_sqs_queue.order_events.url
}

output "cart_events_queue_url" {
  value = aws_sqs_queue.cart_events.url
}

output "fulfillment_events_queue_url" {
  value = aws_sqs_queue.fulfillment_events.url
}

output "event_bus_name" {
  value = aws_cloudwatch_event_bus.main.name
}
