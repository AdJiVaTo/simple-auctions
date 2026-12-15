# Auction Test Results

## Purpose

The purpose was to test the existing auction functionality
and check that it works as expected.

## Testing

I tested the API manually in Postman first and then added
automated tests with using JavaScript.

## Test Results

Test case | Expected | Actual | Result |
---|---|---|---|
Get all auctions | 200 | 200 | Passed |
Create auction without login | 401 | 401 | Passed |
Get nonexistent auction | 404 | 404 | Passed |
Create valid auction | 201 | 201 | Passed |
Create auction with empty name | 400 | 400 | Passed |
Create auction with past end time | 400 | 400 | Passed |
Get auction by ID | 200 | 200 | Passed |

## Problems

During testing, some problems came up:

- Missing database connection string.
- Wrong HTTP method in Postman.
- Wrong body format in Postman.
- Hardcoded auction ID.
- Unsaved Postman request.

I fixed these problems and tested again.
No bugs were found in the tested auction functionality.

## Automated Test Results

I ran the collection twice using Collection Runner.

- Passed: 10
- Failed: 0
- Errors: 0

## Summary:

All seven test cases passed with the expected results.
The auction functionality worked as expected in these tests.