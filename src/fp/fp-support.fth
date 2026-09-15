\ Floating-point test support

\ Test for binary same (when F= is not appropriate)

DFVARIABLE FP1
DFVARIABLE FP2

: (SAME?) ( addr1 addr2 -- flag )
   8 SWAP OVER COMPARE 0= ;

: SAME? ( -- flag ) ( F: r1 r2 -- )
   FP1 DF!  FP2 DF!  FP1 8 FP2 8 COMPARE 0= ;

\ Constants

0e FABS FCONSTANT +0
+0 FNEGATE FCONSTANT -0

[UNDEFINED] +INF [IF]  1e 0e F/ FABS FCONSTANT +INF  [THEN]
[UNDEFINED] -INF [IF]  +INF FNEGATE FCONSTANT -INF  [THEN]

[UNDEFINED] +NAN [IF]  0e 0e F/ FABS FCONSTANT +NAN  [THEN]
[UNDEFINED] -NAN [IF]  +NAN FNEGATE  FCONSTANT -NAN  [THEN]

\ Comparisons and tests

[UNDEFINED] F= [IF]  : F= ( -- flag ) ( F: r1 r2 -- )   0e F~ ;  [THEN]
[UNDEFINED] F<> [IF] : F<> ( -- flag ) ( F: r1 r2 -- )   F= INVERT ;  [THEN]

DFVARIABLE FP3   +NAN FP3 DF!
DFVARIABLE FP4   -NAN FP4 DF!

: FNAN? ( -- flag ) ( F: r -- )
   FP1 DF!  FP1 FP3 (SAME?)  FP1 FP4 (SAME?) OR ;

: +FNAN? ( -- flag ) ( F: r -- )
   FP1 DF!  FP1 FP3 (SAME?) ;

: -FNAN? ( -- flag ) ( F: r -- )
   FP1 DF!  FP1 FP4 (SAME?) ;

\ Error counts

VARIABLE #ERRORS

\ Display an error message followed by the line that had the error.

:NONAME  ( c-addr u -- )
  1 #ERRORS +!  ERROR1 ;

( xt) ERROR-XT !
