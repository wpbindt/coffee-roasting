Feature: Creating roasters 5
  As an application administrator
  I want to add roasters to the application
  So that they can use the application to help them roast coffee

  Scenario: A newly added roaster can be found 5
    Given I add a roaster named "Bob"
    Then I see exactly 1 roasters named "Bob"

  Scenario: No roasters means no roasters 5
    Then I see exactly 0 roasters named "Bob"

  Scenario: Multiple roasters can be added 5
    Given I add a roaster named "Bob"
    Given I add a roaster named "Alice"
    Then I see exactly 1 roasters named "Bob"
    Then I see exactly 1 roasters named "Alice"
