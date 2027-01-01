Feature: Groundskeeper - rock chunks are carried off
  Spec 001, User Story 3. Built in phase 6; nothing here needs a later phase. See
  us1-clearing.feature for the test map.

  Background:
    Given the master test save "gk-base" is up to date
    And the save "gk-base" is loaded
    And the loaded map matches the master test map definition
    And the mod's options are at their starting values
    And the pawn "Wren" stands at (96, 102)

  @us3 @master-save @slow @timeout:900
  Scenario: US3-2, US3-3, US3-5, US3-6 - with no stockpile the chunk goes just outside, and nothing else is touched
    Given a "ChunkGranite" lies at (106, 102)
    And I call the "ChunkGranite" at (106, 102) "loose chunk"
    # US3-6: the game's rock chunks have no forbid switch. A chunk outside the colonist's allowed area is
    # forbidden to that colonist, so the allowed area leaves out column x = 100, where only this chunk lies.
    And a "ChunkGranite" lies at (100, 102)
    And "Wren" is only allowed in the area from (101, 90) to (125, 115)
    And a "ChunkSlagSteel" lies at (101, 101)
    And a "Steel" lies at (101, 103)
    And a corpse of a "Hare" lies at (102, 101)
    And filth "Filth_RubbleRock" lies at (102, 103)
    And a "Granite" is built on the map at (103, 101)
    And a "MineableSteel" is built on the map at (103, 103)
    And a "Wall" is built on the map at (104, 103)
    And the ground from (100, 100) to (106, 104) is marked for ground clearing
    And "Wren" does only "Hauling, Cleaning, Mining, Construction" work
    When the game runs until "loose chunk" lies outside the ground-clearing area, for at most 3000 ticks
    Then "loose chunk" lies outside the ground-clearing area, at most 10 tiles from it
    When I note where "loose chunk" lies
    And the game runs for 3000 ticks
    Then "loose chunk" lies where I noted it
    And there is a "ChunkGranite" at (100, 102)
    And there is a "ChunkSlagSteel" at (101, 101)
    And there is a "Steel" at (101, 103)
    And there is a "Corpse_Hare" at (102, 101)
    And there is a "Filth_RubbleRock" at (102, 103)
    And there is a "Granite" at (103, 101)
    And there is a "MineableSteel" at (103, 103)
    And there is a "Wall" at (104, 103)
    And no errors were logged

  @us3 @master-save @slow @timeout:600
  Scenario: US3-1, US3-4 - a chunk goes to a stockpile that takes it, and one stored inside the area stays
    Given a stockpile zone for rock chunks covers (112, 101) to (113, 102)
    And a stockpile zone for rock chunks covers (104, 104) to (104, 104)
    And a "ChunkGranite" lies at (104, 104)
    And a "ChunkGranite" lies at (102, 102)
    And I call the "ChunkGranite" at (102, 102) "loose chunk"
    And the ground from (100, 100) to (106, 104) is marked for ground clearing
    And "Wren" does only "Hauling" work
    When the game runs until "loose chunk" lies on the ground from (112, 101) to (113, 102), for at most 4000 ticks
    And the game runs for 1500 ticks
    Then there is a "ChunkGranite" at (104, 104)
    And "loose chunk" lies on the ground from (112, 101) to (113, 102)

  # Growing zones all around stand for "no free ground": a chunk is never put down in one.
  @us3 @edge @master-save @slow @timeout:900
  Scenario: Edge, FR-011 - with no free ground within 10 tiles the chunk stays, until there is some
    Given a "ChunkGranite" lies at (101, 101)
    And I call the "ChunkGranite" at (101, 101) "loose chunk"
    And the ground from (100, 100) to (102, 102) is marked for ground clearing
    And a growing zone surrounds the ground from (100, 100) to (102, 102), 10 tiles wide
    And "Wren" does only "Hauling" work
    When the game runs for 2000 ticks
    Then "loose chunk" lies on the ground from (101, 101) to (101, 101)
    And no errors were logged
    When the growing zones are removed
    And the game runs until "loose chunk" lies outside the ground-clearing area, for at most 3000 ticks
    Then "loose chunk" lies outside the ground-clearing area, at most 10 tiles from it

  @us3 @edge @master-save @slow @timeout:600
  Scenario: Edge - a chunk already being carried is still put away when the area goes
    Given a "ChunkGranite" lies at (106, 102)
    And I call the "ChunkGranite" at (106, 102) "loose chunk"
    And the ground from (100, 100) to (108, 104) is marked for ground clearing
    And "Wren" does only "Hauling" work
    When the game runs until "Wren" carries "loose chunk", for at most 2000 ticks
    And the ground from (100, 100) to (108, 104) is taken out of ground clearing
    And the game runs until "loose chunk" lies on the ground again, for at most 2000 ticks
    Then "Wren" carries nothing
    And no errors were logged
