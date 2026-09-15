(         Title:  IEEE Special Data Arithmetic Tests
           File:  ieee-arith-test.fs
         Author:  David N. Williams
        Version:  0.5.2
        License:  Public Domain
  Last revision:  October 2, 2009

The last revision date may reflect cosmetic changes not logged
below.

Version 0.5.2
 2Oct09 * Made compilation conditional for +INF, -INF, +NAN,
          -NAN.

Version 0.5.1
11Jul09 * Fixed tests with two NaN inputs so the output can be
          either of the two, as allowed by IEEE.  Solution
          suggested by Marcel Hendrix.

Version 0.5.0
29Jun09 * Started
 1Jul09 * Mostly finished.
 8Jul09 * Added FNAN? for FSQRT nans.
)

CR .( Running ieee-arith-test)
CR .( -----------------------) CR

DECIMAL
0 #ERRORS !

\ The ttester default for EXACT? is TRUE.  Uncomment the
\ following line if your system needs it to be FALSE:
\ SET-NEAR

  t{ +0 -0     SAME? -> FALSE }t
  t{ -0 +0     SAME? -> FALSE }t

  t{ +0 +0     F= -> TRUE }t
  t{ -0 -0     F= -> TRUE }t
  t{ +0 -0     F= -> TRUE }t
  t{ -0 +0     F= -> TRUE }t

  t{  7e -2e   F= -> FALSE }t
  t{ -2e  7e   F= -> FALSE }t
  t{  7e  7e   F= -> TRUE }t
  t{  7e +inf  F= -> FALSE }t
  t{ +inf 7e   F= -> FALSE }t
  t{  7e -inf  F= -> FALSE }t
  t{ -inf 7e   F= -> FALSE }t
  t{ +inf +inf F= -> TRUE }t
  t{ +inf -inf F= -> FALSE }t
  t{ -inf +inf F= -> FALSE }t
  t{ -inf -inf F= -> TRUE }t
  t{ +nan 7e   F= -> FALSE }t
  t{ -nan 7e   F= -> FALSE }t
  t{  7e +nan  F= -> FALSE }t
  t{  7e -nan  F= -> FALSE }t
  t{ +nan +nan F= -> FALSE }t
  t{ -nan +nan F= -> FALSE }t
  t{ +nan -nan F= -> FALSE }t
  t{ -nan -nan F= -> FALSE }t
  t{ +inf +nan F= -> FALSE }t
  t{ -inf +nan F= -> FALSE }t
  t{ +inf -nan F= -> FALSE }t
  t{ -inf -nan F= -> FALSE }t
  t{ +nan +inf F= -> FALSE }t
  t{ -nan +inf F= -> FALSE }t
  t{ +nan -inf F= -> FALSE }t
  t{ -nan -inf F= -> FALSE }t

  t{ 1e +inf f< -> TRUE }t
  t{ +0   fnan? -> FALSE }t
  t{ -0   fnan? -> FALSE }t
  t{ +inf fnan? -> FALSE }t
  t{ -inf fnan? -> FALSE }t
  t{  1e  fnan? -> FALSE }t
  t{ +nan fnan? -> TRUE }t
  t{ -nan fnan? -> TRUE }t

TESTING F+

\ IEEE-2008 6.3

t{ +0 +0 F+ -> +0 }t
t{ +0 -0 F+ -> +0 }t
t{ -0 +0 F+ -> +0 }t
t{ -0 -0 F+ -> -0 }t

t{ +nan  2e  F+ +FNAN? -> TRUE }t
t{ -nan  2e  F+ -FNAN? -> TRUE }t
t{  3e  +nan F+ +FNAN? -> TRUE }t
t{  3e  -nan F+ -FNAN? -> TRUE }t

t{ +nan +nan F+ +FNAN? -> TRUE }t
t{ -nan +nan F+ FABS +FNAN? -> TRUE }t
t{ +nan -nan F+ FABS +FNAN? -> TRUE }t
t{ -nan -nan F+ -FNAN? -> TRUE }t

t{  2e  +inf F+ -> +inf }t
t{ +inf  7e  F+ -> +inf }t
t{  2e  -inf F+ -> -inf }t
t{ -inf  7e  F+ -> -inf }t

t{ +nan +inf F+ +FNAN? -> TRUE }t
t{ +inf +nan F+ +FNAN? -> TRUE }t
t{ +nan -inf F+ +FNAN? -> TRUE }t
t{ -inf +nan F+ +FNAN? -> TRUE }t
t{ -nan +inf F+ -FNAN? -> TRUE }t
t{ +inf -nan F+ -FNAN? -> TRUE }t
t{ -nan -inf F+ -FNAN? -> TRUE }t
t{ -inf -nan F+ -FNAN? -> TRUE }t

t{ +inf +inf F+ -> +inf }t
t{ +inf -inf F+ FABS +FNAN? -> TRUE }t
t{ -inf +inf F+ FABS +FNAN? -> TRUE }t
t{ -inf -inf F+ -> -inf }t

TESTING F-

t{ +0 +0 F- -> +0 }t
t{ +0 -0 F- -> +0 }t
t{ -0 +0 F- -> -0 }t
t{ -0 -0 F- -> +0 }t

t{ +nan  2e  F- +FNAN? -> TRUE }t
t{ -nan  2e  F- -FNAN? -> TRUE }t
t{  3e  +nan F- +FNAN? -> TRUE }t
t{  3e  -nan F- -FNAN? -> TRUE }t

t{ +nan +nan F- +FNAN? -> TRUE }t
t{ -nan +nan F- FABS +FNAN? -> TRUE }t
t{ +nan -nan F- FABS +FNAN? -> TRUE }t
t{ -nan -nan F- -FNAN? -> TRUE }t

t{  2e  +inf F- -> -inf }t
t{ +inf  7e  F- -> +inf }t
t{  2e  -inf F- -> +inf }t
t{ -inf  7e  F- -> -inf }t

t{ +nan +inf F- +FNAN? -> TRUE }t
t{ +inf +nan F- +FNAN? -> TRUE }t
t{ +nan -inf F- +FNAN? -> TRUE }t
t{ -inf +nan F- +FNAN? -> TRUE }t
t{ -nan +inf F- -FNAN? -> TRUE }t
t{ +inf -nan F- -FNAN? -> TRUE }t
t{ -nan -inf F- -FNAN? -> TRUE }t
t{ -inf -nan F- -FNAN? -> TRUE }t

t{ +inf +inf F- FABS +FNAN? -> TRUE }t
t{ +inf -inf F- -> +inf }t
t{ -inf +inf F- -> -inf }t
t{ -inf -inf F- FABS +FNAN? -> TRUE }t

TESTING F*

t{ +0 +0 F* -> +0 }t
t{ +0 -0 F* -> -0 }t
t{ -0 +0 F* -> -0 }t
t{ -0 -0 F* -> +0 }t

t{ +0  2e F* -> +0 }t
t{ -0  2e F* -> -0 }t
t{ +0 -2e F* -> -0 }t
t{ -0 -2e F* -> +0 }t
t{  2e +0 F* -> +0 }t
t{  2e -0 F* -> -0 }t
t{ -2e +0 F* -> -0 }t
t{ -2e -0 F* -> +0 }t

t{ +nan  2e  F* +FNAN? -> TRUE }t
t{ -nan  2e  F* -FNAN? -> TRUE }t
t{  3e  +nan F* +FNAN? -> TRUE }t
t{  3e  -nan F* -FNAN? -> TRUE }t

t{ +nan +nan F*      +FNAN? -> TRUE }t
t{ -nan +nan F* FABS +FNAN? -> TRUE }t
t{ +nan -nan F* FABS +FNAN? -> TRUE }t
t{ -nan -nan F*      -FNAN? -> TRUE }t

t{  2e  +inf F* -> +inf }t
t{ +inf  7e  F* -> +inf }t
t{  2e  -inf F* -> -inf }t
t{ -inf  7e  F* -> -inf }t

t{ +nan +inf F* +FNAN? -> TRUE }t
t{ +inf +nan F* +FNAN? -> TRUE }t
t{ +nan -inf F* +FNAN? -> TRUE }t
t{ -inf +nan F* +FNAN? -> TRUE }t
t{ -nan +inf F* -FNAN? -> TRUE }t
t{ +inf -nan F* -FNAN? -> TRUE }t
t{ -nan -inf F* -FNAN? -> TRUE }t
t{ -inf -nan F* -FNAN? -> TRUE }t

t{ +inf +inf F* -> +inf }t
t{ +inf -inf F* -> -inf }t
t{ -inf +inf F* -> -inf }t

TESTING F/

t{ +0 +0 F/ FABS +FNAN? -> TRUE }t
t{ +0 -0 F/ FABS +FNAN? -> TRUE }t
t{ -0 +0 F/ FABS +FNAN? -> TRUE }t
t{ -0 -0 F/ FABS +FNAN? -> TRUE }t

t{ +0  2e F/ -> +0 }t
t{ -0  2e F/ -> -0 }t
t{ +0 -2e F/ -> -0 }t
t{ -0 -2e F/ -> +0 }t
t{  2e +0 F/ -> +inf }t
t{  2e -0 F/ -> -inf }t
t{ -2e +0 F/ -> -inf }t
t{ -2e -0 F/ -> +inf }t

t{ +nan  2e  F/ +FNAN? -> TRUE }t
t{ -nan  2e  F/ -FNAN? -> TRUE }t
t{  3e  +nan F/ +FNAN? -> TRUE }t
t{  3e  -nan F/ -FNAN? -> TRUE }t

t{ +nan +nan F/      +FNAN? -> TRUE }t
t{ -nan +nan F/ FABS +FNAN? -> TRUE }t
t{ +nan -nan F/ FABS +FNAN? -> TRUE }t
t{ -nan -nan F/      -FNAN? -> TRUE }t

t{  2e  +inf F/ -> +0 }t
t{ +inf  7e  F/ -> +inf }t
t{  2e  -inf F/ -> -0 }t
t{ -inf  7e  F/ -> -inf }t

t{ +nan +inf F/ +FNAN? -> TRUE }t
t{ +inf +nan F/ +FNAN? -> TRUE }t
t{ +nan -inf F/ +FNAN? -> TRUE }t
t{ -inf +nan F/ +FNAN? -> TRUE }t
t{ -nan +inf F/ -FNAN? -> TRUE }t
t{ +inf -nan F/ -FNAN? -> TRUE }t
t{ -nan -inf F/ -FNAN? -> TRUE }t
t{ -inf -nan F/ -FNAN? -> TRUE }t

t{ +inf +inf F/ FABS +FNAN? -> TRUE }t
t{ +inf -inf F/ FABS +FNAN? -> TRUE }t
t{ -inf +inf F/ FABS +FNAN? -> TRUE }t

TESTING FSQRT

t{ +0 FSQRT -> +0 }t
t{ -0 FSQRT -> -0 }t
t{ +inf FSQRT -> +inf }t
t{ -inf FSQRT FNAN? -> TRUE }t
t{ -1e FSQRT FNAN? -> TRUE }t
t{ +nan FSQRT +FNAN? -> TRUE }t
t{ -nan FSQRT -FNAN? -> TRUE }t
t{ -1e  FSQRT fnan? -> TRUE }t

.( #ERRORS: ) #ERRORS @ . CR
.( End of ieee-arith-test) CR
