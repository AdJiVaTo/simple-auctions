# Requirements & Auction Rules

## 1. Auction Type and Product Category

- Auction type: English auction (ascending bidding).
- Product category: Electronics.
- Bidding is open and visible to all users.
- The highest valid bid wins when the auction ends.

## 2. Bid Amount Validation

- The bid amount must be greater than zero.
- The minimum valid bid amount is 0.01 SEK.
- Zero and negative amounts are rejected.
- Bid amounts must be expressible in whole öre.
- Decimal zeros are allowed.

## 3. First Bid and Bid Increase

- The first bid must be equal or greater than the auction's starting price.
- Every subsequent bid must be greater than the current highest bid.
- The minimum bid increase is 0.01.
- Bids equal to or lower than the current highest bid are rejected.

  ## 4. Auction Start and End Time

- The end time must be later than the start time.
- Bidding is not allowed before the auction starts.
- Bidding is allowed from the start time.
- Bidding is not allowed at or after the end time.
- The auction automatically ends when the end time is reached.

  ## 5. Auction Status and Winner

An auction can have one of the following statuses:

- **Upcoming:** The auction has been created but has not started yet. Bidding is not allowed.
- **Active:** The auction has started and is accepting valid bids.
- **Ended:** The auction has reached its end time. No further bids are accepted.
- **Cancelled:** The auction has been cancelled by an administrator. No further bids are accepted.

### Winner Rules

- The highest valid bid determines the winner when the auction ends.
- An auction with no valid bids ends without a winner.
- If an auction has only one valid bid, that bidder wins.
- A cancelled auction has no winner.
- The winner and final bid amount must be available after the auction ends, if a winner exists.

## 6. User Registration and Authentication

- Users must be able to register with a username and password.
- Usernames must be unique.
- Users must be able to log in using valid credentials.
- Invalid login credentials must be rejected.
- Users must be able to log out.
- Passwords must not be stored in plain text.
- Authentication is required to create auctions and place bids.
- Protected endpoints must reject unauthenticated requests.

  ## 7. Auction Creation

- Only authenticated users can create auctions.
- Every auction must have a title, description, category, starting price, start time and end time.
- The auction creator is registered as the owner.
- Auction owners cannot place bids on their own auctions.
- Invalid auction data must be rejected.

  ## 8. Auction Listing, Filtering and Sorting

- Users must be able to list all active auctions.
- Users must be able to view individual auctions and their bid history.
- Auctions must be filterable by category and status.
- Auctions must be sortable by price and end time.
- Sorting in ascending and descending order.
- If no auctions match the selected filters, an empty list is returned.

  ## 9. User Auctions and Bidding History

- Authenticated users must be able to view their own auctions.
- Own auctions must include upcoming, active, ended and cancelled auctions.
- Authenticated users must be able to view auctions they have placed bids on, even after those auctions have ended.
- Users must only receive their own results when requesting personal auction or bidding history.
- If no results exist, an empty list is returned.

  ## 10. Administration and Authorization

- The system must support regular users and administrators.
- Only administrators can cancel upcoming or active auctions.
- Regular users cannot perform administrative actions.
- Cancelled auctions can't accept further bids.
- Unauthorized requests to administrative endpoints should be rejected.

  ## 11. Concurrent Bidding

- Simultaneous bids must follow the same bidding rules as individual bids.
- Each bid must be validated against the current highest bid before being accepted.
- If two users submit the same bid amount simultaneously, only one bid can be accepted.
- Concurrent requests must not result in invalid bids or inconsistent auction data.
