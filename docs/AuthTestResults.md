# Authentication test results

## Purpose

Test user registration and authentication with the following points:

* Users must be able to register with a username and password.
* Usernames must be unique.
* Users must be able to log in using valid credentials.
* Invalid login credentials must be rejected.
* Users must be able to log out.
* Passwords must not be stored in plain text.
* Authentication is required to create auctions and place bids.
* Protected endpoints must reject unauthenticated requests.

## Testing

The testing was done as integration testing from endpoints through to the database with an xunit project, using helper classes derived from WebApplicationFactory and IAsyncLifetime and the TestDatabase class for setup of the tests. The tables were emptied before and after each test, forcing every test to create its own testing data. Running the tests in the terminal required an environment variable to be added every time the terminal was restarted.

## Test results

### Auth_ShouldRegisterLoginKeepSessionAndLogout()

Test case | Expected | Actual | Result | Extra check |
---|---|---|---|---|
Register user | 201 | 201 | Passed | Registration email = returned user email |
Check user isn't logged in | 401 | 401 | Passed | |
Login | 200 | 200 | Passed | Session cookie contains "SimpleAuctions.Session=" |
Check session exists | 200 | 200 | Passed | Session response contains "authenticated": true and user Id = logged in user Id |
Other client shouldn't share session | 401 | 401 | Passed | |
Logout | 204 | 204 | Passed | |
Check session is gone | 401 | 401 | Passed | |

### CreateUser_ShouldRejectDuplicateUsername()

Test case | Expected | Actual | Result | Extra check |
---|---|---|---|---|
Register user | 201 | 201 | Passed | Registration email = returned user email |
Register same user again | 409 | 409 | Passed | |

### Login_ShouldFail_WithWrongCredentials()

Test case | Expected | Actual | Result | Extra check |
---|---|---|---|---|
Register user | 201 | 201 | Passed | |
Login with wrong email | 401 | 401 | Passed | |
Check user isn't logged in | 401 | 401 | Passed | |
Login with wrong password | 401 | 401 | Passed | |
Check user isn't logged in | 401 | 401 | Passed | |

### Auth_PasswordShouldNotBeStoredInPlainText()

Test case | Expected | Actual | Result | Extra check |
---|---|---|---|---|
Register user | 201 | 201 | Passed | |
Login | 200 | 200 | Passed | Login email = returned user email. Returned user contains no "password" or "passwordHash" |
Check password in database | PasswordHash ≠ password | PasswordHash ≠ password | Passed | User exists in database |

### AuthenticationIsRequiredToCreateAuctionsAndPlaceBids()

Test case | Expected | Actual | Result | Extra check |
---|---|---|---|---|
Register auction user | 201 | 201 | Passed | |
Register bid user | 201 | 201 | Passed | |
Create auction without login | 401 | 401 | Passed | |
Login auction user | 200 | 200 | Passed | |
Create auction with login | 201 | 201 | Passed | Returned auction name and end time = sent values. Seller Id = auction user Id |
Logout | 204 | 204 | Passed | |
Place bid without login | 401 | 401 | Passed | |
Login bid user | 200 | 200 | Passed | |
Place bid with login | 201 | 201 | Passed | Returned bid amount = sent amount. Buyer Id = bid user Id. Auction Id = created auction Id |

## Problems

The following problems showed up during test creation:

* Wrong HTTP method - Caused by different CookieSecurePolicy in the "Testing" environment and in the Development environment.
* Wrong body format in a few different places.
* Starting debugging with the "Run or debug"-dropdown doesn't see the ConnectionString environment variable and I found no viable solution.
* Starting debugging of the test-project by pressing F5 skipped all breakpoints. I found no solution to this problem either.
* An older test failed when I pushed my changes to Github, because I had changed some code that was really horrible, so I had to change it back, which didn't present any problems with these tests.

Claude Code helped me fix the problems that were possible to fix, except for the last one. I fixed that using CTRL-Z in the affected files.

## Summary

In the final version, all the tests passed when pushed to Github.
