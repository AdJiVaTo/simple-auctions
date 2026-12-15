# Bid Test Results

## Purpose

The purpose was to test the existing bidding functionality
and also check that it works.

I tested the API manually in Postman and then added
automated tests with JavaScript.
I created a seller, buyer and an auction for the tests.

## Tested

* Buyer to place a bid without being logged in.
* Buyer places a valid bid.
* Buyer places a bid with zero amount.
* Buyer places a bid with negative amount.
* Buyer places a wrong decimal bid (100.123).
* Can we see the bid history corretly.
* Was the valid bid saved.
* Make sure invalid bids were not saved in database.

## Problems

Problems i did myself.

- Incorrect URL in Postman.
- Unsaved Postman request.

I fixed these problems and tested again.
For the bid tests, no bugs where found.

## Automated Test Results

I ran the collection twice while using the Collection Runner in Postman.

- Passed: 11
- Failed: 0
- Errors: 0

## Conclusion

All six test cases passed with the expected results.
The valid bid was saved and the invalid bids were rejected.