#if WORKSHOP_USE_REPOSITORY_SOURCES || WORKSHOP_USE_SUDOKU_FSM_API
global using FsmApiCompat = TheSingularityWorkshop.FSM_API.FsmApi;
#else
global using FsmApiCompat = TheSingularityWorkshop.FSM_API.FSM_API;
#endif
