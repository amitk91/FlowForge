# FlowForge - API Design Specification

**Version**: 1.0  
**Date**: January 15, 2026

---

## Base URL

```
Development: https://localhost:5001/api
Production:  https://api.flowforge.com/api
```

---

## Authentication

All endpoints except `/health` require authentication.

**Authorization Header**:
```
Authorization: Bearer <JWT_TOKEN>
```

**Error Response**:
```json
{
  "error": "Unauthorized",
  "message": "Invalid or missing authentication token",
  "statusCode": 401
}
```

---

## Standard Response Format

### Success Response
```json
{
  "success": true,
  "data": { ... },
  "meta": {
    "timestamp": "2026-01-15T10:30:00Z",
    "requestId": "uuid"
  }
}
```

### Error Response
```json
{
  "success": false,
  "error": {
    "code": "VALIDATION_ERROR",
    "message": "Invalid input data",
    "details": [
      {
        "field": "title",
        "message": "Title is required"
      }
    ]
  },
  "meta": {
    "timestamp": "2026-01-15T10:30:00Z",
    "requestId": "uuid"
  }
}
```

### Pagination
```json
{
  "success": true,
  "data": [...],
  "pagination": {
    "page": 1,
    "pageSize": 20,
    "totalItems": 150,
    "totalPages": 8
  }
}
```

---

## HTTP Status Codes

| Code | Meaning | Usage |
|------|---------|-------|
| 200 | OK | Successful GET, PUT, PATCH |
| 201 | Created | Successful POST |
| 204 | No Content | Successful DELETE |
| 400 | Bad Request | Validation error |
| 401 | Unauthorized | Missing/invalid auth |
| 403 | Forbidden | Insufficient permissions |
| 404 | Not Found | Resource doesn't exist |
| 409 | Conflict | Resource conflict |
| 422 | Unprocessable | Business rule violation |
| 429 | Too Many Requests | Rate limit exceeded |
| 500 | Internal Server Error | Server error |

---

## API Endpoints

## 1. Authentication API

### POST /api/auth/login
Authenticate user with Entra ID.

**Request**:
```json
{
  "token": "entra_id_token"
}
```

**Response** (200):
```json
{
  "accessToken": "jwt_token",
  "refreshToken": "refresh_token",
  "expiresIn": 3600,
  "user": {
    "id": "uuid",
    "name": "John Doe",
    "email": "john@company.com",
    "role": "User"
  }
}
```

---

### POST /api/auth/refresh
Refresh access token.

**Request**:
```json
{
  "refreshToken": "refresh_token"
}
```

**Response** (200):
```json
{
  "accessToken": "new_jwt_token",
  "expiresIn": 3600
}
```

---

### POST /api/auth/logout
Revoke tokens.

**Request**: Empty body

**Response** (204): No content

---

### GET /api/auth/me
Get current user profile.

**Response** (200):
```json
{
  "id": "uuid",
  "name": "John Doe",
  "email": "john@company.com",
  "role": "User",
  "status": "Active",
  "createdAt": "2026-01-01T00:00:00Z",
  "lastLoginAt": "2026-01-15T10:00:00Z"
}
```

---

## 2. Users API

### GET /api/users
List all users.

**Authorization**: Admin, Manager

**Query Parameters**:
- `page` (int, default: 1)
- `pageSize` (int, default: 20)
- `status` (Active|Inactive)
- `role` (Admin|Manager|User)
- `search` (string)

**Response** (200):
```json
{
  "data": [
    {
      "id": "uuid",
      "name": "John Doe",
      "email": "john@company.com",
      "role": "User",
      "status": "Active",
      "createdAt": "2026-01-01T00:00:00Z"
    }
  ],
  "pagination": { ... }
}
```

---

### GET /api/users/{userId}
Get user details.

**Authorization**: Admin, Manager, or self

**Response** (200):
```json
{
  "id": "uuid",
  "name": "John Doe",
  "email": "john@company.com",
  "role": "User",
  "status": "Active",
  "createdAt": "2026-01-01T00:00:00Z",
  "lastLoginAt": "2026-01-15T10:00:00Z"
}
```

---

### PUT /api/users/{userId}
Update user profile.

**Authorization**: Admin or self (limited fields)

**Request**:
```json
{
  "name": "John Smith",
  "email": "john.smith@company.com"
}
```

**Response** (200): Updated user object

---

### PATCH /api/users/{userId}/status
Update user status.

**Authorization**: Admin

**Request**:
```json
{
  "status": "Inactive"
}
```

**Response** (200): Updated user object

---

### POST /api/users/{userId}/roles
Assign role to user.

**Authorization**: Admin

**Request**:
```json
{
  "role": "Manager"
}
```

**Response** (200): Updated user object

---

### DELETE /api/users/{userId}/roles/{roleId}
Revoke role from user.

**Authorization**: Admin

**Response** (204): No content

---

## 3. Tasks API

### POST /api/tasks
Create new task.

**Authorization**: All authenticated users

**Request**:
```json
{
  "title": "Implement user authentication",
  "description": "Add Entra ID authentication to the API",
  "priority": "High",
  "dueDate": "2026-01-20T00:00:00Z",
  "assigneeId": "uuid",
  "workflowId": "uuid"
}
```

**Validation**:
- `title`: required, 3-200 chars
- `description`: optional, max 5000 chars
- `priority`: Low|Medium|High|Critical
- `dueDate`: must be future date
- `assigneeId`: must be active user
- `workflowId`: must exist

**Response** (201):
```json
{
  "id": "uuid",
  "title": "Implement user authentication",
  "description": "Add Entra ID authentication to the API",
  "priority": "High",
  "status": "New",
  "dueDate": "2026-01-20T00:00:00Z",
  "assigneeId": "uuid",
  "assigneeName": "John Doe",
  "creatorId": "uuid",
  "creatorName": "Jane Smith",
  "workflowId": "uuid",
  "workflowName": "Standard Development",
  "createdAt": "2026-01-15T10:30:00Z",
  "updatedAt": "2026-01-15T10:30:00Z"
}
```

---

### GET /api/tasks
List tasks.

**Authorization**: All authenticated users

**Query Parameters**:
- `page` (int, default: 1)
- `pageSize` (int, default: 20)
- `status` (New|InProgress|Blocked|Completed)
- `priority` (Low|Medium|High|Critical)
- `assigneeId` (uuid)
- `workflowId` (uuid)
- `sortBy` (title|priority|dueDate|createdAt)
- `sortOrder` (asc|desc)

**Response** (200): Paginated task list

---

### GET /api/tasks/{taskId}
Get task details.

**Authorization**: User with access to task

**Response** (200):
```json
{
  "id": "uuid",
  "title": "Implement user authentication",
  "description": "Add Entra ID authentication to the API",
  "priority": "High",
  "status": "InProgress",
  "dueDate": "2026-01-20T00:00:00Z",
  "assignee": {
    "id": "uuid",
    "name": "John Doe",
    "email": "john@company.com"
  },
  "creator": {
    "id": "uuid",
    "name": "Jane Smith",
    "email": "jane@company.com"
  },
  "workflow": {
    "id": "uuid",
    "name": "Standard Development"
  },
  "createdAt": "2026-01-15T10:30:00Z",
  "updatedAt": "2026-01-15T11:00:00Z",
  "stateHistory": [
    {
      "state": "New",
      "enteredAt": "2026-01-15T10:30:00Z",
      "exitedAt": "2026-01-15T11:00:00Z",
      "durationHours": 0.5
    }
  ],
  "comments": [...]
}
```

---

### PUT /api/tasks/{taskId}
Update entire task.

**Authorization**: Owner, Manager, Admin

**Request**: Same as create

**Response** (200): Updated task object

---

### PATCH /api/tasks/{taskId}
Partial task update.

**Authorization**: Owner, Manager, Admin

**Request**:
```json
{
  "priority": "Critical",
  "dueDate": "2026-01-18T00:00:00Z"
}
```

**Response** (200): Updated task object

---

### DELETE /api/tasks/{taskId}
Delete task (soft delete).

**Authorization**: Owner (if not started), Manager, Admin

**Response** (204): No content

---

### PATCH /api/tasks/{taskId}/status
Change task status.

**Authorization**: Assignee, Manager, Admin

**Request**:
```json
{
  "status": "InProgress",
  "comment": "Starting work on this task"
}
```

**Response** (200): Updated task object

**Errors**:
- 422: Invalid state transition

---

### PATCH /api/tasks/{taskId}/assignee
Reassign task.

**Authorization**: Manager, Admin

**Request**:
```json
{
  "assigneeId": "uuid",
  "reason": "Better suited for this developer"
}
```

**Response** (200): Updated task object

---

### PATCH /api/tasks/bulk
Bulk update tasks.

**Authorization**: Manager, Admin

**Request**:
```json
{
  "taskIds": ["uuid1", "uuid2", "uuid3"],
  "updates": {
    "status": "InProgress",
    "priority": "High"
  }
}
```

**Response** (200):
```json
{
  "successful": ["uuid1", "uuid2"],
  "failed": [
    {
      "taskId": "uuid3",
      "error": "Invalid state transition"
    }
  ]
}
```

---

### GET /api/tasks/search
Search tasks.

**Authorization**: All authenticated users

**Query Parameters**:
- `q` (string): Search query (searches title and description)
- `assignee` (uuid)
- `status` (string)
- `priority` (string)
- `from` (date): Due date from
- `to` (date): Due date to
- `page` (int)
- `pageSize` (int)

**Response** (200): Paginated search results

---

## 4. Task Comments API

### POST /api/tasks/{taskId}/comments
Add comment to task.

**Authorization**: User with access to task

**Request**:
```json
{
  "content": "This is a comment with **markdown** support"
}
```

**Response** (201):
```json
{
  "id": "uuid",
  "taskId": "uuid",
  "author": {
    "id": "uuid",
    "name": "John Doe"
  },
  "content": "This is a comment with **markdown** support",
  "createdAt": "2026-01-15T10:30:00Z",
  "isDeleted": false
}
```

---

### GET /api/tasks/{taskId}/comments
Get task comments.

**Authorization**: User with access to task

**Query Parameters**:
- `page` (int)
- `pageSize` (int)

**Response** (200): Paginated comments list

---

### PATCH /api/tasks/{taskId}/comments/{commentId}
Edit comment.

**Authorization**: Comment author, Admin

**Request**:
```json
{
  "content": "Updated comment content"
}
```

**Response** (200): Updated comment object

---

### DELETE /api/tasks/{taskId}/comments/{commentId}
Hide comment (soft delete).

**Authorization**: Comment author, Admin

**Response** (204): No content

---

## 5. Workflows API

### POST /api/workflows
Create workflow.

**Authorization**: Admin

**Request**:
```json
{
  "name": "Bug Fix Workflow",
  "description": "Workflow for bug fixes",
  "states": [
    {
      "name": "New",
      "type": "Initial"
    },
    {
      "name": "In Progress",
      "type": "Intermediate"
    },
    {
      "name": "Fixed",
      "type": "Terminal"
    }
  ],
  "transitions": [
    {
      "fromState": "New",
      "toState": "In Progress",
      "requiresApproval": false
    },
    {
      "fromState": "In Progress",
      "toState": "Fixed",
      "requiresApproval": true,
      "approverRole": "Manager"
    }
  ]
}
```

**Response** (201): Created workflow object

---

### GET /api/workflows
List workflows.

**Authorization**: All authenticated users

**Response** (200): List of workflows

---

### GET /api/workflows/{workflowId}
Get workflow details.

**Authorization**: All authenticated users

**Response** (200): Workflow object with states and transitions

---

### PUT /api/workflows/{workflowId}
Update workflow.

**Authorization**: Admin

**Request**: Same as create

**Response** (200): Updated workflow object

---

### DELETE /api/workflows/{workflowId}
Delete workflow.

**Authorization**: Admin

**Note**: Cannot delete if tasks are using it

**Response** (204): No content

---

## 6. Audit API

### GET /api/audit
Search audit logs.

**Authorization**: Admin

**Query Parameters**:
- `userId` (uuid)
- `action` (string): Event type
- `entityType` (string): Task|User|Workflow
- `entityId` (uuid)
- `from` (datetime)
- `to` (datetime)
- `page` (int)
- `pageSize` (int)

**Response** (200):
```json
{
  "data": [
    {
      "id": "uuid",
      "timestamp": "2026-01-15T10:30:00Z",
      "user": {
        "id": "uuid",
        "name": "John Doe"
      },
      "eventType": "TaskStatusChanged",
      "entityType": "Task",
      "entityId": "uuid",
      "action": "Updated status from New to InProgress",
      "oldValue": {"status": "New"},
      "newValue": {"status": "InProgress"},
      "ipAddress": "192.168.1.1",
      "userAgent": "Mozilla/5.0..."
    }
  ],
  "pagination": { ... }
}
```

---

### GET /api/audit/{entityType}/{entityId}
Get audit history for specific entity.

**Authorization**: Admin

**Response** (200): List of audit events for entity

---

### GET /api/audit/export
Export audit logs to CSV.

**Authorization**: Admin

**Query Parameters**: Same as GET /api/audit

**Response** (200): CSV file download

---

## 7. Reports API

### GET /api/reports/sla-breaches
SLA breach report.

**Authorization**: Manager, Admin

**Query Parameters**:
- `from` (date, required)
- `to` (date, required)
- `workflowId` (uuid, optional)

**Response** (200):
```json
{
  "dateRange": {
    "from": "2026-01-01",
    "to": "2026-01-15"
  },
  "summary": {
    "totalBreaches": 25,
    "totalTasks": 200,
    "breachRate": 12.5
  },
  "byWorkflow": [
    {
      "workflowId": "uuid",
      "workflowName": "Standard Development",
      "breaches": 15,
      "tasks": 120,
      "breachRate": 12.5
    }
  ],
  "byState": [
    {
      "state": "In Progress",
      "breaches": 10,
      "avgBreachHours": 12.5
    }
  ]
}
```

---

### GET /api/reports/task-completion
Task completion report.

**Authorization**: Manager, Admin

**Query Parameters**:
- `from` (date, required)
- `to` (date, required)
- `workflowId` (uuid, optional)
- `assigneeId` (uuid, optional)

**Response** (200):
```json
{
  "dateRange": {
    "from": "2026-01-01",
    "to": "2026-01-15"
  },
  "summary": {
    "totalTasks": 200,
    "completedTasks": 180,
    "completionRate": 90.0,
    "avgCompletionHours": 48.5
  },
  "byPriority": [
    {
      "priority": "Critical",
      "completed": 10,
      "total": 12,
      "rate": 83.3,
      "avgHours": 24.0
    }
  ]
}
```

---

### GET /api/reports/workflow-efficiency
Workflow efficiency report.

**Authorization**: Manager, Admin

**Query Parameters**:
- `workflowId` (uuid, required)
- `from` (date, required)
- `to` (date, required)

**Response** (200):
```json
{
  "workflow": {
    "id": "uuid",
    "name": "Standard Development"
  },
  "dateRange": {
    "from": "2026-01-01",
    "to": "2026-01-15"
  },
  "stateMetrics": [
    {
      "state": "In Progress",
      "taskCount": 50,
      "avgHours": 12.5,
      "medianHours": 10.0,
      "minHours": 2.0,
      "maxHours": 48.0
    }
  ]
}
```

---

### GET /api/reports/{reportType}/export
Export report to CSV.

**Authorization**: Manager, Admin

**Path Parameters**:
- `reportType`: sla-breaches | task-completion | workflow-efficiency

**Query Parameters**: Same as corresponding report endpoint

**Response** (200): CSV file download

---

## 8. Admin API

### GET /api/admin/settings
Get system settings.

**Authorization**: Admin

**Response** (200):
```json
{
  "notifications": {
    "enabled": true,
    "retryCount": 3,
    "retryDelays": [30, 120, 600]
  },
  "slas": {
    "businessHoursOnly": true,
    "businessHours": {
      "start": "09:00",
      "end": "17:00"
    }
  },
  "security": {
    "tokenExpiryMinutes": 60,
    "refreshTokenExpiryDays": 7
  }
}
```

---

### PUT /api/admin/settings
Update system settings.

**Authorization**: Admin

**Request**: Same structure as GET response

**Response** (200): Updated settings

---

### GET /api/admin/templates
List notification templates.

**Authorization**: Admin

**Response** (200): List of templates

---

### POST /api/admin/templates
Create notification template.

**Authorization**: Admin

**Request**:
```json
{
  "type": "TaskAssignment",
  "subject": "Task Assigned: {{taskTitle}}",
  "body": "You have been assigned: {{taskTitle}}\n\nDescription: {{description}}",
  "variables": ["taskTitle", "description"]
}
```

**Response** (201): Created template

---

### PUT /api/admin/templates/{templateId}
Update template.

**Authorization**: Admin

**Response** (200): Updated template

---

### DELETE /api/admin/templates/{templateId}
Delete template.

**Authorization**: Admin

**Response** (204): No content

---

## 9. Health API

### GET /health
Basic health check.

**Authorization**: None

**Response** (200):
```json
{
  "status": "Healthy"
}
```

---

### GET /health/ready
Readiness check (includes dependencies).

**Authorization**: None

**Response** (200):
```json
{
  "status": "Healthy",
  "checks": [
    {
      "name": "Database",
      "status": "Healthy",
      "duration": "15ms"
    },
    {
      "name": "ServiceBus",
      "status": "Healthy",
      "duration": "23ms"
    },
    {
      "name": "Redis",
      "status": "Healthy",
      "duration": "8ms"
    }
  ],
  "totalDuration": "46ms"
}
```

---

### GET /health/live
Liveness check (minimal).

**Authorization**: None

**Response** (200):
```json
{
  "status": "Alive"
}
```

---

## Error Codes

| Code | Description |
|------|-------------|
| `VALIDATION_ERROR` | Input validation failed |
| `UNAUTHORIZED` | Authentication required |
| `FORBIDDEN` | Insufficient permissions |
| `NOT_FOUND` | Resource not found |
| `CONFLICT` | Resource conflict |
| `BUSINESS_RULE_VIOLATION` | Business rule not satisfied |
| `RATE_LIMIT_EXCEEDED` | Too many requests |
| `INTERNAL_ERROR` | Server error |
| `SERVICE_UNAVAILABLE` | Dependency unavailable |

---

## Rate Limiting

**Limits**:
- 100 requests per minute per user
- 1000 requests per hour per user

**Headers**:
```
X-RateLimit-Limit: 100
X-RateLimit-Remaining: 85
X-RateLimit-Reset: 1642251600
```

---

## Versioning

API uses URL versioning:
```
/api/v1/tasks
/api/v2/tasks
```

Current version: **v1**

---

## Postman Collection

Available at: `/api/postman/collection.json`

---

## OpenAPI/Swagger

Interactive API documentation: `/swagger`
