\---



\### `VERIFICATION.md`



```markdown

\# HubLink — Acceptance \& Verification Checklist



\*\*Pair Members:\*\* Brent Marcus C. Ocaya \& Partner's Full Name  

\*\*Test Environment:\*\* Local HubLink Service (`http://127.0.0.1:5081`)



| ID | Acceptance Scenario | Status | How It Was Verified |

| :--- | :--- | :--- | :--- |

| \*\*AC-01\*\* | Retrieve shipment information from the provided API for a configured branch. | Verified | Launched HubLink with `BaseUrl` set to `http://127.0.0.1:5081` and `BranchCode` set to `BR-001` on `/api/shipments`. Confirmed real HTTP GET request loaded all 5 fixture shipments (`HUB-1001` to `HUB-1005`) with tracking number, origin, destination, status, and UTC timestamp. |

| \*\*AC-02\*\* | Apply different shipment status filters. | Verified | Selected `Pending`, `InTransit`, `Delivered`, and `Exception` in the status filter dropdown and confirmed only matching records appeared in the `DataGrid`. Selected `All` and verified all 5 records were restored locally without triggering another HTTP request. |

| \*\*AC-03\*\* | Examine the operational summary. | Verified | Inspected the operational summary cards while switching status filters on `BR-001`. Confirmed totals reflected the full retrieved branch dataset (`Total: 5`, `Pending: 1`, `InTransit: 2`, `Delivered: 1`, `Exception: 1`) regardless of active filter. |

| \*\*AC-04\*\* | Refresh information from the service. | Verified | Clicked \*\*Refresh / Retry\*\* (including against `/api/test/shipments?branchCode=BR-001\&mode=delay` with an extended client timeout). Confirmed the loading indicator appeared, the refresh command disabled to prevent duplicate requests, and the UI remained responsive. |

| \*\*AC-05\*\* | Encounter an unavailable service, request timeout, or unsuccessful HTTP response. | Verified | Tested (1) stopped local server (`HttpRequestException`), (2) `mode=bad-request` (HTTP 400), (3) `mode=server-error` (HTTP 500), and (4) `mode=delay` with `TimeoutSeconds: 3`. Confirmed understandable error messages, stale-data warning banner when previous rows were displayed, and successful recovery on retry. |

| \*\*AC-06\*\* | Receive an empty or invalid response. | Verified | Tested `BranchCode: "BR-999"` and `mode=empty`, confirming 0 rows were handled as a valid empty state (`No shipments found`). Tested `mode=invalid-json`, confirming malformed JSON produced a JSON parsing error message. |

| \*\*AC-07\*\* | Export shipment information while a status filter is active. | Verified | Filtered `BR-001` shipments and exported via \*\*Export Filtered CSV\*\*. Inspected the generated CSV file to verify exact header order (`TrackingNumber,Origin,Destination,Status,LastUpdatedUtc`), matching filtered rows, and RFC-4180 double-quote escaping for commas and quotes. |

| \*\*AC-08\*\* | Attempt an export that cannot be completed. | Verified | Switched to `BR-999` (0 displayed records) and clicked \*\*Export Filtered CSV\*\*; confirmed the application blocked the export and displayed an error message without claiming the file was created. |

