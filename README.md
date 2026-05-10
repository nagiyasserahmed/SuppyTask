# Overview

This system eliminates synchronous processing bottlenecks that cause server crashes during high traffic. It uses a decoupled architecture to handle large batches reliably and at scale.



# Architecture Diagram
<img src="./Docs/Images/request_data_flow.png" width="700"/>


# Request Pipeline

###  *Api*
- Receives the request, validates it, and assigns a `BatchId`.
- Publishes the message to RabbitMQ.

###  *Worker*
- Pulls the message from the queue when resources are available.
- Updates the SQLite database and marks the batch as complete.


# Failure Handling & Resilience

###  *Retry Strategy*
We implemented an Exponential Backoff policy using MassTransit. If the database is locked or a transient error occurs, the system waits  `5s` before retrying.

### *Dead Letter Queue* (DLQ)
If a message fails after all retry attempts, it is moved to an error queue for manual inspection, ensuring no data is lost.


# Idempotency Approach

To avoid duplicate processing, we use a **Check-then-Act** pattern:

- Every request is tracked in a `ProcessedBatches` table by its unique `BatchId`.
- Before the Worker processes an update, it queries the database to see if the `BatchId` already exists.
- If found, the Worker acknowledges the message and discards it without performing redundant database writes.


# Future Improvements

- We can implement an in-memory strategy using **Redis** to avoid hitting the database on every request to check ProcessedBatches.
- We can use **Docker** to speed up development and deployment
- We can create a seperate layer (**Infrastructure**) for persistence.
- We can Implement Validation with "FluentValidation".
- Implement a RateLimiting to avoid  brute-force attacks and DDoS attacks.

# Setup

1. ### Prerequisites


* .NET 8 SDK
* RabbitMQ (Must be running locally on port `5672`)


2. ### Installation


* Clone the repository and navigate to the project root.
* Run the database migrations to create the SQLite file:
```bash
dotnet ef database update --project Suppy.Core --startup-project Suppy.Api

```




3. ### Running the Application


* Both the API and Worker must be running simultaneously to process updates.
* **Option A (VS/Rider):** Configure the solution to use **Multiple Startup Projects** and set both `Suppy.Api` and `Suppy.Worker` to **Start**.
* **Option B (CLI):** Run each project in a separate terminal:
```bash
dotnet run --project Suppy.Api
# and
dotnet run --project Suppy.Worker

```


* The API's Swagger documentation will be available at: `http://localhost:<api_port>/swagger`.