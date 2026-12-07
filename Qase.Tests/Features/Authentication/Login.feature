Feature:Autentication
As an Qase user
I want to log in
So that I can access the application

Scenario: Valid credentials open Projects page
    Given the Qase login page is displayed
    When I log in with valid credentials
    Then the Projects page should be displayed
    
    
Scenario: Invalid credentials are rejected
    Given the Qase login page is displayed
    When I log in with invalid credentials
    Then the Reset password page is displayed
