Feature: Groundskeeper - look states
  One scenario per thing the feature puts on screen, each ending in a named screenshot, for the
  Lead Developer's look check against mockup round 1. Run with -Filter @looks, once all phases are
  built. The pictures are the point; the steps before them only reach the state. See
  us1-clearing.feature for the test map.

  Background:
    Given the master test save "gk-base" is up to date
    And the save "gk-base" is loaded
    And the loaded map matches the master test map definition
    And the mod's options are at their starting values
    And a "Plant_Grass" grows at (101, 101)
    And a "Plant_Bush" grows at (103, 103)
    And a "Plant_TreeOak" grows at (105, 102)
    And a "ChunkGranite" lies at (102, 103)
    And I move the camera to (103, 102)

  @looks @master-save
  Scenario: Look - both buttons in the Zone tab
    When I open the Architect tab "Zone"
    And the game runs for 5 ticks
    Then the Zone tab lists the ground clearing buttons straight after the allowed area buttons
    And I take a screenshot "zone-tab-buttons"

  @looks @master-save
  Scenario: Look - the area up close, with Expand selected
    Given the ground from (100, 100) to (106, 104) is marked for ground clearing
    When I zoom the camera to 12 cells
    And I select the ground clearing button "Expand ground clearing"
    And the game runs for 5 ticks
    Then the ground-clearing area is being drawn in lime-yellow
    And I take a screenshot "area-expand-close"

  @looks @master-save
  Scenario: Look - the area from far out, in two patches
    Given the ground from (100, 100) to (106, 104) is marked for ground clearing
    And the ground from (114, 106) to (122, 112) is marked for ground clearing
    When I zoom the camera to 60 cells
    And I select the ground clearing button "Expand ground clearing"
    And the game runs for 5 ticks
    Then the ground-clearing area is being drawn in lime-yellow
    And I take a screenshot "area-expand-far"

  @looks @master-save
  Scenario: Look - the area with Clear selected and part taken out
    Given the ground from (100, 100) to (106, 104) is marked for ground clearing
    And the ground from (102, 101) to (104, 103) is taken out of ground clearing
    When I zoom the camera to 12 cells
    And I select the ground clearing button "Clear ground clearing"
    And the game runs for 5 ticks
    Then the ground-clearing area is being drawn in lime-yellow
    And I take a screenshot "area-clear-selected"

  @looks @master-save
  Scenario: Look - no button selected, no color
    Given the ground from (100, 100) to (106, 104) is marked for ground clearing
    When I zoom the camera to 12 cells
    And the game runs for 5 ticks
    Then the ground-clearing area is not being drawn
    And I take a screenshot "area-not-shown"

  @looks @window @master-save
  Scenario: Look - the options page as it opens
    When I open the options of Groundskeeper
    And the game runs for 5 ticks
    Then I take a screenshot "options-open"
    And I close all dialogs

  @looks @window @master-save
  Scenario: Look - the options page with Only show ticked on
    When I open the options of Groundskeeper
    And I switch "Only show ticked" on in the options
    And the game runs for 5 ticks
    Then the shown plants are exactly the ticked ones
    And I take a screenshot "options-only-ticked"
    And I close all dialogs

  @looks @window @master-save
  Scenario: Look - the options page while searching
    When I open the options of Groundskeeper
    And I type "tree" into the plant search
    And the game runs for 5 ticks
    Then every shown plant has "tree" in its name
    And I take a screenshot "options-search"
    And I close all dialogs

  @looks @window @master-save
  Scenario: Look - the options page with no match
    When I open the options of Groundskeeper
    And I type "no plant is called this" into the plant search
    And the game runs for 5 ticks
    Then no plants are shown and the list says "No plants found."
    And I take a screenshot "options-no-match"
    And I close all dialogs
