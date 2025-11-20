Feature: Website navigation and invoice validation

Scenario: Navigate through all main pages via menu
  Given I am on the Home page
  When I navigate to the Home page via the main menu
  Then the page title should contain "Home"

  When I navigate to the Invoices page via the main menu
  Then the page title should contain "Invoices"

  When I navigate to the Privacy page via the main menu
  Then the page title should contain "Privacy"


Scenario: Verify invoice summary matches total of individual rows
  Given I navigate to the invoices page
  When I get all invoice amounts
  And I get the summary amount
  Then the sum of invoices should match the summary

Scenario: Verify specific invoice amount
  Given I navigate to the invoices page
  When I get the amount for invoice "1634"
  Then invoice "1634" amount should be 423.99
