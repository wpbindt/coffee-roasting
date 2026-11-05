Feature: Creating roasters
  As an application administrator
  I want to add roasters to the application
  So that they can use the application to help them roast coffee

  Scenario: A newly added roaster can be found
    Given I add a roaster named "Bob"
    Then I see exactly one roaster named "Bob"
