# HubLink — Regional Logistics Data Exchange

**Course:** ITSD81 — Desktop Application Development (Performance Task 5)  
**Developers (Pair):**
- Brent Marcus C. Ocaya
- Darryl Macarandan

## Overview
HubLink is an Avalonia UI (.NET / C#) MVVM desktop client that retrieves branch shipment records from a central REST API, summarizes status counts, filters records locally, handles service failures and invalid payloads gracefully, and exports filtered shipment views to RFC-4180 compliant CSV files.

## AI Assistance Acknowledgment
AI-assisted development tools (Google Gemini) were consulted for initial Avalonia MVVM project scaffolding, HttpClient error-handling structure, RFC-4180 CSV escaping logic, and documentation formatting. All implementation integration, testing, and verification were completed and validated by the pair.

## Configuration
Edit `appsettings.json` in the project root before building or running:

```json
{
  "HubLinkApi": {
    "BaseUrl": "[http://127.0.0.1:5081](http://127.0.0.1:5081)",
    "EndpointPath": "/api/shipments",
    "BranchCode": "BR-001",
    "TestMode": "",
    "TimeoutSeconds": 5
  }
}



