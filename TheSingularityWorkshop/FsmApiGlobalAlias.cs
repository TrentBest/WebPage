#if WORKSHOP_USE_REPOSITORY_SOURCES || WORKSHOP_USE_SUDOKU_FSM_API
global using FSM_API = TheSingularityWorkshop.FSM_API.FsmApi;
#else
global using FSM_API = TheSingularityWorkshop.FSM_API.FSM_API;
#endif
