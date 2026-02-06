# CloudRetail AWS Infrastructure
# Terraform configuration for AWS cloud deployment
# Implements: Requirement 1 (Cloud Architecture), Requirement 5 (Fault Tolerance), Requirement 8 (Monitoring)

terraform {
  required_version = ">= 1.5.0"
  
  required_providers {
    aws = {
      source  = "hashicorp/aws"
      version = "~> 5.0"
    }
  }

  # Backend configuration for state management
  backend "s3" {
    bucket         = "cloudretail-terraform-state"
    key            = "infrastructure/terraform.tfstate"
    region         = "us-east-1"
    encrypt        = true
    dynamodb_table = "cloudretail-terraform-locks"
  }
}

# Variables
variable "environment" {
  description = "Deployment environment"
  type        = string
  default     = "production"
}

variable "region" {
  description = "AWS region"
  type        = string
  default     = "us-east-1"
}

variable "db_password" {
  description = "Database master password"
  type        = string
  sensitive   = true
}

# Provider configuration
provider "aws" {
  region = var.region

  default_tags {
    tags = {
      Project     = "CloudRetail"
      Environment = var.environment
      ManagedBy   = "Terraform"
    }
  }
}

# Data sources
data "aws_availability_zones" "available" {
  state = "available"
}

data "aws_caller_identity" "current" {}

# Locals
locals {
  name_prefix = "cloudretail-${var.environment}"
  azs         = slice(data.aws_availability_zones.available.names, 0, 3)
}

# VPC Module
module "vpc" {
  source = "./modules/vpc"

  name_prefix = local.name_prefix
  azs         = local.azs
  environment = var.environment
}

# RDS Aurora Module (Requirement 1: Cloud Databases)
module "database" {
  source = "./modules/rds"

  name_prefix        = local.name_prefix
  vpc_id             = module.vpc.vpc_id
  private_subnet_ids = module.vpc.private_subnet_ids
  db_password        = var.db_password
  environment        = var.environment
}

# ECS Cluster Module (Requirement 1: Containers)
module "ecs" {
  source = "./modules/ecs"

  name_prefix        = local.name_prefix
  vpc_id             = module.vpc.vpc_id
  private_subnet_ids = module.vpc.private_subnet_ids
  public_subnet_ids  = module.vpc.public_subnet_ids
  environment        = var.environment
}

# API Gateway Module (Requirement 2: API Gateway)
module "api_gateway" {
  source = "./modules/api-gateway"

  name_prefix = local.name_prefix
  environment = var.environment
}

# Messaging Module (Requirement 4: Real-Time Data)
module "messaging" {
  source = "./modules/messaging"

  name_prefix = local.name_prefix
  environment = var.environment
}

# Monitoring Module (Requirement 8: Monitoring)
module "monitoring" {
  source = "./modules/monitoring"

  name_prefix    = local.name_prefix
  environment    = var.environment
  ecs_cluster_id = module.ecs.cluster_id
}

# Outputs
output "vpc_id" {
  description = "VPC ID"
  value       = module.vpc.vpc_id
}

output "ecs_cluster_name" {
  description = "ECS Cluster name"
  value       = module.ecs.cluster_name
}

output "rds_endpoint" {
  description = "RDS Aurora endpoint"
  value       = module.database.endpoint
}

output "api_gateway_url" {
  description = "API Gateway URL"
  value       = module.api_gateway.api_url
}
