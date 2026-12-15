Feature: Coffee beans 10
  As a roaster
  I want to add coffee beans to the application
  So I can keep track of which beans I use in my roasts

  Scenario: No saved beans 10
    Given I add a roaster named "Dak"
    Then "Dak" sees the following beans:
        | Name |

  Scenario: Save one type of bean 10
    Given I add a roaster named "Dak"
    When "Dak" adds a bean called "Milky cake"
    Then "Dak" sees the following beans:
        | Name |
        | Milky cake |

  Scenario: Save two types of beans 10
    Given I add a roaster named "Dak"
    When "Dak" adds a bean called "Milky cake"
    When "Dak" adds a bean called "Lemongrass"
    Then "Dak" sees the following beans:
        | Name |
        | Milky cake |
        | Lemongrass |
