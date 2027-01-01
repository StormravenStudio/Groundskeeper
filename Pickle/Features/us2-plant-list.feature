Feature: Groundskeeper - choosing which plants to leave alone
  Spec 001, User Story 2. Built in phase 5; nothing here uses the switches of phase 8. The list is
  used through the options window, as the player does; these scenarios test what the window does,
  never its layout. See us1-clearing.feature for the test map.

  "Restart" is played by writing the options to disk and reading them back as at a game start; a
  real restart is a manual check.

  Background:
    Given the master test save "gk-base" is up to date
    And the save "gk-base" is loaded
    And the loaded map matches the master test map definition
    And the mod's options are at their starting values
    And the pawn "Wren" stands at (96, 102)

  @us2 @window @master-save
  Scenario: US2-1, US2-2, US2-3 - every plant is listed, the starting ones ticked, and the list can be narrowed
    When I open the options of Groundskeeper
    Then the options list every plant in the game, each with its mod
    And the ticked plants are exactly the starting plants in this game
    And the ticked count matches the ticked plants
    When I type "GRAS" into the plant search
    Then every shown plant has "gras" in its name
    And the shown plants include "Plant_Grass"
    And the shown plants do not include "Plant_TreeOak"
    When I pick the mod "Core" in the plant filter
    Then every shown plant is from the mod "Core"
    And every shown plant has "gras" in its name
    When I type "" into the plant search
    And I pick the mod "All mods" in the plant filter
    And I tick "Plant_Grass" in the options
    And I switch "Only show ticked" on in the options
    Then the shown plants are exactly the ticked ones
    # The row stays until the list is narrowed again, so a slip can be put right.
    When I untick "Plant_Grass" in the options
    Then the shown plants include "Plant_Grass"
    And the ticked count matches the ticked plants
    When I type "grass" into the plant search
    Then the shown plants do not include "Plant_Grass"
    When I type "no plant is called this" into the plant search
    Then no plants are shown and the list says "No plants found."
    And no errors were logged

  @us2 @master-save @slow @timeout:600
  Scenario: US2-4, US2-5, FR-014 - ticked on the way it is not cut, by hand it is, unticked it is cut again
    Given a "Plant_Dandelion" grows at (110, 102)
    And a "Plant_Grass" grows at (114, 102)
    And the ground from (108, 100) to (116, 104) is marked for ground clearing
    And "Wren" does only "PlantCutting" work
    When the game runs until "Wren" is doing the job "GK_CutInArea" on (110, 102), for at most 1000 ticks
    And I open the options of Groundskeeper
    And I tick "Plant_Dandelion" in the options
    And I close all dialogs
    And the game runs for 2 ticks
    Then "Wren" is not doing the job "GK_CutInArea" on (110, 102)
    When the game runs until there is no "Plant_Grass" at (114, 102), for at most 3000 ticks
    And the game runs for 600 ticks
    Then the "Plant_Dandelion" at (110, 102) is unharmed
    Given a "Plant_Dandelion" grows at (112, 104)
    And the plant at (112, 104) is ordered cut by hand
    When the game runs until there is no "Plant_Dandelion" at (112, 104), for at most 3000 ticks
    Then the "Plant_Dandelion" at (110, 102) is unharmed
    When I open the options of Groundskeeper
    And I untick "Plant_Dandelion" in the options
    And I close all dialogs
    And the game runs until there is no "Plant_Dandelion" at (110, 102), for at most 3000 ticks
    Then no errors were logged

  # Every plant in the game that has Prevent Cutting is ticked and has it on at the start, so both are switched off first.
  @us2 @edge @requires:Royalty @master-save @slow @timeout:600
  Scenario: Edge, FR-013 - Prevent Cutting turned on during the cutting stops the work
    Given a "Plant_TreeAnima" grows at (102, 102)
    And Prevent Cutting is switched off for the plant at (102, 102)
    And the ground from (100, 100) to (108, 104) is marked for ground clearing
    When I open the options of Groundskeeper
    And I untick "Plant_TreeAnima" in the options
    And I close all dialogs
    Given "Wren" does only "PlantCutting" work
    When the game runs until "Wren" is doing the job "GK_CutInArea" on (102, 102), for at most 1000 ticks
    And the game runs until "Wren" is cutting, for at most 500 ticks
    And Prevent Cutting is switched on for the plant at (102, 102)
    And the game runs for 2 ticks
    Then "Wren" is not doing the job "GK_CutInArea" on (102, 102)
    Given a "Plant_Grass" grows at (108, 102)
    When the game runs until there is no "Plant_Grass" at (108, 102), for at most 3000 ticks
    And the game runs for 600 ticks
    Then there is a "Plant_TreeAnima" at (102, 102)
    And no errors were logged

  # Wren does no Growing work, so the zone and the pot stay as the scenario sets them.
  @us2 @requires:Royalty @master-save @slow @timeout:900
  Scenario: US2-6, US2-7, SC-003 - Prevent Cutting, crops, planted flowers and a ticked stump are left alone
    Given a growing zone covers (100, 100) to (102, 101)
    And a sown "Plant_Rice" grows at (101, 100)
    And a "Plant_Grass" grows at (101, 101)
    And a "Plant_Rose" is planted in a plant pot at (100, 104)
    And a "Plant_TreeAnima" grows at (104, 104)
    And Prevent Cutting is switched on for the plant at (104, 104)
    And a "Plant_TreeOak" grows at (104, 100)
    And a "Plant_Dandelion" grows at (103, 101)
    And a "Plant_Dandelion" grows at (108, 102)
    When I open the options of Groundskeeper
    And I untick "Plant_TreeAnima" in the options
    And I tick "ChoppedStump" in the options
    And I close all dialogs
    Given the ground from (100, 100) to (108, 104) is marked for ground clearing
    And "Wren" does only "PlantCutting" work
    When the game runs until there is no "Plant_TreeOak" at (104, 100), for at most 5000 ticks
    And the game runs until there is no "Plant_Dandelion" at (103, 101), for at most 3000 ticks
    And the game runs until there is no "Plant_Dandelion" at (108, 102), for at most 3000 ticks
    And the game runs for 1500 ticks
    Then the "Plant_Rice" at (101, 100) is unharmed
    And the "Plant_Grass" at (101, 101) is unharmed
    And the "Plant_Rose" at (100, 104) is unharmed
    And the "Plant_TreeAnima" at (104, 104) is unharmed
    And there is a "ChoppedStump" at (104, 100)
    And no plant on the map is marked for cutting
    # Planted, but the zone is gone: it counts as wild (S5).
    When the growing zones are removed
    And the game runs until there is no "Plant_Rice" at (101, 100), for at most 3000 ticks
    Then no errors were logged

  @us2 @master-save
  Scenario: US2-8, US2-9 - ticks survive a restart, a missing mod's plant included
    When I open the options of Groundskeeper
    And I tick "Plant_Dandelion" in the options
    And I close all dialogs
    And the options list the missing plant "GK_Test_GonePlant" as ticked
    And the options are written to disk and read back as at a game start
    Then the options still list the plant "Plant_Dandelion" as ticked
    And the options still list the plant "GK_Test_GonePlant" as ticked
    When I open the options of Groundskeeper
    Then the ticked count matches the ticked plants
    And no errors were logged
