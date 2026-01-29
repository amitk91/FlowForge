# FlowForge - Runbooks

## Overview

This document contains operational procedures and troubleshooting guides for the FlowForge platform.

---

## Table of Contents

1. [Service Health Checks](#service-health-checks)
2. [Common Issues](#common-issues)
3. [Deployment Procedures](#deployment-procedures)
4. [Database Operations](#database-operations)
5. [Service Bus Operations](#service-bus-operations)
6. [Monitoring & Alerts](#monitoring--alerts)
7. [Incident Response](#incident-response)

---

## Service Health Checks

### Check All Services Status

```bash
# Check Auth API
curl https://api.flowforge.com/auth/health

# Check Task API
curl https://api.flowforge.com/tasks/health

# Check Workflow API
curl https://api.flowforge.com/workflows/health

# Check Audit API
curl https://api.flowforge.com/audit/health
```

### Check Azure Service Status

```bash
# Login to Azure
az login

# Check App Service status
az webapp show --name app-flowforge-auth --resource-group rg-flowforge --query "state"

# Check Service Bus status
az servicebus namespace show --name sb-flowforge --resource-group rg-flowforge --query "status"

# Check SQL Database status
az sql db show --name flowforge-db --server sql-flowforge --resource-group rg-flowforge --query "status"

# Check Redis Cache status
az redis show --name redis-flowforge --resource-group rg-flowforge --query "provisioningState"
```

---

## Common Issues

### Issue: High API Response Times

**Symptoms**:
- API response times > 2 seconds
- Users reporting slow performance

**Diagnosis**:
```bash
# Check Application Insights for slow requests
az monitor app-insights query \
  --app flowforge-insights \
  --analytics-query "requests | where duration > 2000 | summarize count() by name"
```

**Resolution**:
1. Check database performance
2. Verify Redis cache is working
3. Review Polly circuit breaker status
4. Check for N+1 query issues
5. Scale up/out if needed

---

### Issue: Service Bus Messages in Dead Letter Queue

**Symptoms**:
- Messages not being processed
- Dead letter queue depth increasing

**Diagnosis**:
```bash
# Check dead letter queue
az servicebus queue show \
  --name notifications \
  --namespace-name sb-flowforge \
  --resource-group rg-flowforge \
  --query "deadLetterMessageCount"
```

**Resolution**:
1. Review dead letter messages
2. Check for serialization issues
3. Verify message format
4. Reprocess or discard messages
5. Fix root cause in code

---

### Issue: Authentication Failures

**Symptoms**:
- Users unable to login
- 401 Unauthorized errors

**Diagnosis**:
1. Check Entra ID status
2. Verify JWT token validation
3. Check API Management policies
4. Review Application Insights logs

**Resolution**:
```bash
# Check recent authentication failures
az monitor app-insights query \
  --app flowforge-insights \
  --analytics-query "requests | where resultCode == 401 | top 10 by timestamp desc"
```

---

## Deployment Procedures

### Deploy API Service

```bash
# Navigate to service directory
cd services/auth-api

# Build the project
dotnet build --configuration Release

# Publish
dotnet publish --configuration Release --output ./publish

# Deploy to Azure App Service
az webapp deployment source config-zip \
  --resource-group rg-flowforge \
  --name app-flowforge-auth \
  --src ./publish.zip
```

### Deploy React App

```bash
# Navigate to frontend
cd frontend/web-app

# Build production bundle
npm run build

# Deploy to Azure Static Web Apps (or App Service)
az staticwebapp deploy \
  --name stapp-flowforge \
  --resource-group rg-flowforge \
  --source ./dist
```

---

## Database Operations

### Run Database Migrations

```bash
cd services/auth-api

# Update database
dotnet ef database update

# Rollback to specific migration
dotnet ef database update <MigrationName>
```

### Create Database Backup

```bash
# Create backup
az sql db export \
  --server sql-flowforge \
  --name flowforge-db \
  --admin-user sqladmin \
  --admin-password <password> \
  --storage-key <storage-key> \
  --storage-key-type StorageAccessKey \
  --storage-uri https://storageaccount.blob.core.windows.net/backups/flowforge-backup.bacpac
```

### Query Performance Monitoring

```sql
-- Find slow queries
SELECT TOP 10
    query_stats.query_hash AS "Query Hash",
    query_stats.execution_count AS "Execution Count",
    query_stats.total_worker_time / 1000000 AS "Total CPU Time (s)",
    query_stats.total_elapsed_time / 1000000 AS "Total Duration (s)",
    SUBSTRING(query_text.text, 1, 100) AS "Query Text"
FROM sys.dm_exec_query_stats AS query_stats
CROSS APPLY sys.dm_exec_sql_text(query_stats.sql_handle) AS query_text
ORDER BY query_stats.total_worker_time DESC;
```

---

## Service Bus Operations

### Check Queue Depth

```bash
# Check notification queue
az servicebus queue show \
  --name notifications \
  --namespace-name sb-flowforge \
  --resource-group rg-flowforge \
  --query "messageCount"
```

### Purge Queue (Emergency)

```bash
# Use with caution - deletes all messages
az servicebus queue purge \
  --name notifications \
  --namespace-name sb-flowforge \
  --resource-group rg-flowforge
```

---

## Monitoring & Alerts

### View Recent Errors

```bash
# Query Application Insights
az monitor app-insights query \
  --app flowforge-insights \
  --analytics-query "exceptions | where timestamp > ago(1h) | summarize count() by problemId"
```

### Check Alert Rules

```bash
# List all alert rules
az monitor metrics alert list \
  --resource-group rg-flowforge
```

---

## Incident Response

### P1 Incident (Service Down)

1. **Acknowledge** - Confirm you're investigating
2. **Assess** - Check service health endpoints
3. **Mitigate** - Restart services if needed
4. **Investigate** - Review logs and metrics
5. **Resolve** - Apply fix
6. **Document** - Create post-mortem

### Commands for Quick Restart

```bash
# Restart App Service
az webapp restart \
  --name app-flowforge-auth \
  --resource-group rg-flowforge

# Restart all services
az webapp restart --name app-flowforge-auth --resource-group rg-flowforge
az webapp restart --name app-flowforge-tasks --resource-group rg-flowforge
az webapp restart --name app-flowforge-workflows --resource-group rg-flowforge
az webapp restart --name app-flowforge-audit --resource-group rg-flowforge
```

---

## Useful Queries

### Application Insights KQL Queries

```kql
// API Performance Overview
requests
| where timestamp > ago(1h)
| summarize
    RequestCount = count(),
    AvgDuration = avg(duration),
    P95Duration = percentile(duration, 95)
  by name
| order by P95Duration desc

// Error Rate
requests
| where timestamp > ago(1h)
| summarize
    Total = count(),
    Failures = countif(success == false)
| extend ErrorRate = (Failures * 100.0) / Total

// Dependency Failures
dependencies
| where timestamp > ago(1h)
| where success == false
| summarize count() by type, name

// Exception Details
exceptions
| where timestamp > ago(1h)
| project timestamp, problemId, message, outerMessage
| order by timestamp desc
```

---

## Maintenance Windows

### Planned Maintenance

1. **Notify users** - 24 hours in advance
2. **Create backup** - Database and configuration
3. **Deploy during low traffic** - Typically 2-4 AM
4. **Monitor closely** - Watch for issues
5. **Rollback plan ready** - Test rollback procedure

### Maintenance Checklist

- [ ] Backup databases
- [ ] Test rollback procedure
- [ ] Update maintenance banner
- [ ] Notify stakeholders
- [ ] Deploy changes
- [ ] Run smoke tests
- [ ] Monitor for 1 hour
- [ ] Remove maintenance banner
- [ ] Send completion notice

---

## Emergency Contacts

*To be filled in during Phase 1*

- **Primary Contact**: 
- **Secondary Contact**: 
- **Azure Support**: 
- **On-Call Rotation**: 

---

## Post-Incident Template

```markdown
# Incident Report - [Date]

## Summary
[Brief description]

## Timeline
- HH:MM - Issue detected
- HH:MM - Incident declared
- HH:MM - Root cause identified
- HH:MM - Fix applied
- HH:MM - Service restored

## Root Cause
[Detailed explanation]

## Resolution
[What was done to fix it]

## Action Items
- [ ] Prevent future occurrences
- [ ] Update monitoring
- [ ] Document lessons learned
```

---

*This runbook will be expanded as the project progresses through implementation phases.*
