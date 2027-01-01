Feature: Groundskeeper - a clearing that stays clear
  Spec 001, User Story 1. Built in phase 4; nothing here needs a later phase. The test map is the
  master save "gk-base" (specs/001-ground-clearing/test-plan.md): flat bare soil, no wild plants
  coming up by themselves, no home area, and two colonists, Wren and Tam, who do no work until a
  scenario says so. "Something is left alone" is only believed after the same colonist has cut
  something else, farther away.

  Background:
    Given the master test save "gk-base" is up to date
    And the save "gk-base" is loaded
    And the loaded map matches the master test map definition
    And the mod's options are at their starting values
    And the pawn "Wren" stands at (96, 102)

  @us1 @master-save
  Scenario: US1-1 - the two buttons are in the Zone tab, each with its picture and description
    Then the Zone tab lists the ground clearing buttons straight after the allowed area buttons
    And the button "Expand ground clearing" has the picture "UI/Designators/GroundClearingOn" and the description "Mark ground that colonists keep clear. They cut plants and trees, carry off rock chunks, and clear away sand and snow. Choose what to leave alone in the mod's options."
    And the button "Clear ground clearing" has the picture "UI/Designators/GroundClearingOff" and the description "Take ground out of the area that colonists keep clear. Nothing that was removed comes back."

  @us1 @master-save
  Scenario: US1-2, US1-4 - dragging marks the ground, and the color shows only while a button is selected
    Then the ground-clearing area is empty
    And the ground-clearing area is not being drawn
    When I select the ground clearing button "Expand ground clearing"
    And the ground from (100, 100) to (106, 104) is marked for ground clearing
    Then the ground-clearing area is exactly the ground from (100, 100) to (106, 104)
    And the ground-clearing area is being drawn in lime-yellow
    When I deselect the ground clearing button
    Then the ground-clearing area is not being drawn
    When I select the ground clearing button "Clear ground clearing"
    Then the ground-clearing area is being drawn in lime-yellow

  @us1 @master-save @slow @timeout:600
  Scenario: US1-5, US1-7, US1-9 - grass, bush and flowers are cut without orders, and again when they come back
    Given a "Plant_Grass" grows at (98, 102)
    And a "Plant_Grass" grows at (102, 101)
    And a "Plant_Bush" grows at (102, 103)
    And a "Plant_Dandelion" grows at (104, 102)
    And the ground from (100, 100) to (106, 104) is marked for ground clearing
    And "Wren" does only "PlantCutting" work
    When the game runs until "Wren" is doing the job "GK_CutInArea", for at most 1000 ticks
    Then the activity of "Wren" reads "cutting "
    When the game runs until there is no "Plant_Grass" at (102, 101), for at most 3000 ticks
    And the game runs until there is no "Plant_Bush" at (102, 103), for at most 3000 ticks
    And the game runs until there is no "Plant_Dandelion" at (104, 102), for at most 3000 ticks
    And the game runs for 600 ticks
    # Nearer to Wren than anything she cut.
    Then the "Plant_Grass" at (98, 102) is unharmed
    And no plant on the map is marked for cutting
    Given a "Plant_Grass" has just come up at (103, 102)
    When the game runs until there is no "Plant_Grass" at (103, 102), for at most 3000 ticks
    Then the "Plant_Grass" at (98, 102) is unharmed
    And no errors were logged

  @us1 @master-save @slow @timeout:600
  Scenario: US1-6, S2 - a hand order comes first, and a tree in the area gives the same wood as one cut by hand
    Given a "Plant_TreeOak" grows at (102, 102)
    And a "Plant_TreeOak" grows at (114, 102)
    And the plant at (114, 102) is ordered cut by hand
    And the ground from (100, 100) to (106, 104) is marked for ground clearing
    And I note how much "WoodLog" is on the map as "start"
    And "Wren" does only "PlantCutting" work
    When the game runs until there is no "Plant_TreeOak" at (114, 102), for at most 5000 ticks
    And the game runs until there is no "ChoppedStump" at (114, 102), for at most 2000 ticks
    # The nearer tree, in the area, waits for the ordered one.
    Then the "Plant_TreeOak" at (102, 102) is unharmed
    When I note how much "WoodLog" is on the map as "by hand"
    And the game runs until there is no "Plant_TreeOak" at (102, 102), for at most 5000 ticks
    And the game runs until there is no "ChoppedStump" at (102, 102), for at most 2000 ticks
    And I note how much "WoodLog" is on the map as "by area"
    Then the "WoodLog" gained from "start" to "by hand" and from "by hand" to "by area" differ by at most 2

  @us1 @requires:Royalty @master-save @slow @timeout:600
  Scenario: US1-8, SC-001 - the anima tree and its grass stay, with the options never opened
    Given a "Plant_TreeAnima" grows at (102, 102)
    And a "Plant_GrassAnima" grows at (101, 102)
    And a "Plant_GrassAnima" grows at (103, 102)
    And a "Plant_Grass" grows at (106, 102)
    And the ground from (100, 100) to (106, 104) is marked for ground clearing
    And "Wren" does only "PlantCutting" work
    When the game runs until there is no "Plant_Grass" at (106, 102), for at most 3000 ticks
    And the game runs for 2000 ticks
    Then the "Plant_TreeAnima" at (102, 102) is unharmed
    And the "Plant_GrassAnima" at (101, 102) is unharmed
    And the "Plant_GrassAnima" at (103, 102) is unharmed

  @us1 @master-save @slow @timeout:600
  Scenario: US1-3 - ground taken out of the area is no longer cleared, and nothing removed comes back
    Given a "Plant_Grass" grows at (101, 102)
    And the ground from (100, 100) to (108, 104) is marked for ground clearing
    And "Wren" does only "PlantCutting" work
    When the game runs until there is no "Plant_Grass" at (101, 102), for at most 3000 ticks
    Given a "Plant_Grass" grows at (102, 102)
    And a "Plant_Grass" grows at (108, 102)
    When the ground from (100, 100) to (104, 104) is taken out of ground clearing
    Then the ground-clearing area is exactly the ground from (105, 100) to (108, 104)
    When the game runs until there is no "Plant_Grass" at (108, 102), for at most 3000 ticks
    And the game runs for 600 ticks
    Then the "Plant_Grass" at (102, 102) is unharmed
    And there is no "Plant_Grass" at (101, 102)

  @us1 @edge @master-save @slow @timeout:600
  Scenario: Edges - walled in, reserved by another, or marked to be moved, a plant is left and nothing goes wrong
    Given a "Plant_Grass" grows at (102, 102)
    And walls close in the cell (102, 102)
    And a "Plant_Bush" grows at (100, 104)
    And "Tam" holds a reservation on the thing at (100, 104)
    And a "Plant_Grass" grows at (108, 102)
    And the ground from (100, 100) to (108, 104) is marked for ground clearing
    And "Wren" does only "PlantCutting" work
    When the game runs until there is no "Plant_Grass" at (108, 102), for at most 3000 ticks
    And the game runs for 2000 ticks
    Then the "Plant_Grass" at (102, 102) is unharmed
    And the "Plant_Bush" at (100, 104) is unharmed
    And "Wren" is not doing the job "GK_CutInArea"
    And no errors were logged
    # A tree the player wants to move. Asked, not run: the game's own extraction would take it.
    Given a "Plant_TreeOak" grows at (106, 100)
    And a "Plant_TreeOak" grows at (106, 104)
    And the tree at (106, 100) is marked for extraction
    Then the work "GK_CutPlantsInArea" is not offered to "Wren" at (106, 100)
    And the work "GK_CutPlantsInArea" is offered to "Wren" at (106, 104)

  @us1 @master-save @slow @timeout:600
  Scenario: US1-10 - plant cutting switched off, or ground outside the allowed area, is not cleared by that colonist
    Given a "Plant_Grass" grows at (101, 102)
    And a "Plant_Grass" grows at (107, 102)
    And the ground from (100, 100) to (108, 104) is marked for ground clearing
    And "Wren" does only "Hauling" work
    And the pawn "Tam" stands at (110, 102)
    And "Tam" is only allowed in the area from (106, 98) to (114, 106)
    And "Tam" does only "PlantCutting" work
    When the game runs until there is no "Plant_Grass" at (107, 102), for at most 3000 ticks
    And the game runs for 2000 ticks
    # Wren stands nearer to it and may not cut; Tam may cut but may not go there.
    Then the "Plant_Grass" at (101, 102) is unharmed
    And "Wren" is not doing the job "GK_CutInArea"

  @us1 @master-save @slow @timeout:900
  Scenario: US1-11, FR-021 - added to a running colony it starts empty, and the area survives saving and loading
    Given a "Plant_Grass" grows at (102, 102)
    When the game is reloaded from a save without the ground-clearing data
    Then the ground-clearing area is empty
    And no errors were logged
    Given the ground from (100, 100) to (106, 104) is marked for ground clearing
    When I save and reload the game
    Then the ground-clearing area is exactly the ground from (100, 100) to (106, 104)
    Given "Wren" does only "PlantCutting" work
    When the game runs until there is no "Plant_Grass" at (102, 102), for at most 3000 ticks
    Then no errors were logged

  @us1 @edge @ideology @requires:Ideology @master-save @slow @timeout:600
  Scenario: Edge - a colonist whose beliefs forbid cutting trees leaves the tree
    Given the colony's ideoligion forbids cutting trees
    And a "Plant_TreeOak" grows at (102, 102)
    And a "Plant_Grass" grows at (106, 102)
    And the ground from (100, 100) to (106, 104) is marked for ground clearing
    And "Wren" does only "PlantCutting" work
    When the game runs until there is no "Plant_Grass" at (106, 102), for at most 3000 ticks
    And the game runs for 1500 ticks
    Then the "Plant_TreeOak" at (102, 102) is unharmed
    And no errors were logged

  # Assumption in the spec (research R4, read from the game's code and not yet tried).
  @us1 @edge @requires:Odyssey @master-save @slow @timeout:600
  Scenario: Edge - a ripe boomshroom is cut without exploding
    Given a "Boomshroom" grows at (102, 102)
    And the ground from (100, 100) to (106, 104) is marked for ground clearing
    And "Wren" does only "PlantCutting" work
    When the game runs until there is no "Boomshroom" at (102, 102), for at most 3000 ticks
    And the game runs for 60 ticks
    Then there is no fire on the map
    And the pawn "Wren" is healthy

  @us1 @edge @biotech @requires:Biotech @master-save @slow @timeout:600
  Scenario: Edge - a mechanoid that cuts plants clears the area too
    Given the pawn "Tam" stands at (96, 106)
    And a colony mechanoid "Scythe" of kind "Mech_Agrihand" under the control of "Tam" stands at (98, 102)
    And a "Plant_Grass" grows at (102, 102)
    And the ground from (100, 100) to (106, 104) is marked for ground clearing
    When the game runs until there is no "Plant_Grass" at (102, 102), for at most 3000 ticks
    Then no errors were logged
