Feature: Roasting coffee
  As a roaster
  I want to save information about my roasts
  So I can track my recipes over time, and adjust my roasting accordingly

  @ui
  Scenario: Roasters can add roasts
    Given I add a roaster named "Bob"
    When "Bob" roasts some coffee with the roaster settings set to 10:00 and heat 5
    Then I can see a roast with heat 5 and duration 10:00 in "Bob"'s roasts list

  Scenario: Roasts must have a positive heat
    Given I add a roaster named "Bob"
    Then "Bob" cannot roast some coffee with the roaster settings set to 10:00 and heat -1
