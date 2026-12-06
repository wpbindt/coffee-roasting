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

  Scenario: Roasts have a time associated with them
    Given I add a roaster named "Bob"
    Given The time is "2023-11-13T20:30:21Z" on "Bob"'s watch
    When "Bob" roasts some coffee with the roaster settings set to 10:00 and heat 5
    Then "Bob" can see a roast was done at "2023-11-13T20:30:21Z"

  @ui
  Scenario: Roasts record which bean was used
    Given I add a roaster named "Bob"
    When "Bob" adds a bean called "Milky cake"
    When "Bob" roasts "Milky cake" with the roaster settings set to 10:00 and heat 5
    Then I can see a roast of "Milky cake" with heat 5 and duration 10:00 in "Bob"'s roasts list

  Scenario: Roasting without naming a bean
    Given I add a roaster named "Bob"
    When "Bob" roasts some coffee with the roaster settings set to 10:00 and heat 5
    Then I can see a roast with no bean in "Bob"'s roasts list

  Scenario: Roasts must use a bean the roaster has saved
    Given I add a roaster named "Bob"
    Then "Bob" cannot roast "Lemongrass" with the roaster settings set to 10:00 and heat 5
