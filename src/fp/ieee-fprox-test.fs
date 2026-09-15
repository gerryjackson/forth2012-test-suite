(   Title:  IEEE F~ Tests
     File:  ieee-fprox-test.fs
   Author:  David N. Williams
  Version:  0.5.1
  License:  Public Domain
  Revised:  July 1, 2009

Version 0.5.1
 1Jul09 * Inserted FABS in definitions of +inf and +0.

Version 0.5.0
29Jun09 * Started.
30Jun09 * Released.
)

CR .( Running ieee-fprox-test)
CR .( -----------------------) CR

DECIMAL
0 #ERRORS !

\ The ttester default for EXACT? is TRUE.  Uncomment the
\ following line if your system needs it to be FALSE:
\ SET-NEAR

TESTING EQUALITY OF FLOATING-POINT ENCODING

  t{ +0 -0     SAME? -> FALSE }t
  t{ -0 +0     SAME? -> FALSE }t

  t{ +0 +0     F= -> TRUE }t
  t{ -0 -0     F= -> TRUE }t
  t{ +0 -0     F= -> TRUE }t
  t{ -0 +0     F= -> TRUE }t

t{  7e -2e  +0 F~ -> FALSE }t
t{ -2e  7e  +0 F~ -> FALSE }t
t{  7e  7e  +0 F~ -> TRUE }t

t{  7e +inf  +0 F~ -> FALSE }t
t{ +inf 7e   +0 F~ -> FALSE }t
t{  7e -inf  +0 F~ -> FALSE }t
t{ -inf 7e   +0 F~ -> FALSE }t

t{ +inf +inf  +0 F~ -> TRUE }t
t{ +inf -inf  +0 F~ -> FALSE }t
t{ -inf +inf  +0 F~ -> FALSE }t
t{ -inf -inf  +0 F~ -> TRUE }t

t{ +nan 7e   +0 F~ -> FALSE }t
t{ -nan 7e   +0 F~ -> FALSE }t
t{  7e +nan  +0 F~ -> FALSE }t
t{  7e -nan  +0 F~ -> FALSE }t

\ Per IEEE-754, anything compared to NaN is false

t{ +nan +nan  +0 F~ -> FALSE }t
t{ -nan +nan  +0 F~ -> FALSE }t
t{ +nan -nan  +0 F~ -> FALSE }t
t{ -nan -nan  +0 F~ -> FALSE }t

t{ +nan +nan  -0 F~ -> FALSE }t
t{ -nan +nan  -0 F~ -> FALSE }t
t{ +nan -nan  -0 F~ -> FALSE }t
t{ -nan -nan  -0 F~ -> FALSE }t

t{ +inf +nan  +0 F~ -> FALSE }t
t{ -inf +nan  +0 F~ -> FALSE }t
t{ +inf -nan  +0 F~ -> FALSE }t
t{ -inf -nan  +0 F~ -> FALSE }t

t{ +nan +inf  +0 F~ -> FALSE }t
t{ -nan +inf  +0 F~ -> FALSE }t
t{ +nan -inf  +0 F~ -> FALSE }t
t{ -nan -inf  +0 F~ -> FALSE }t

t{ +0 +0  -0 F~ -> TRUE }t
t{ +0 -0  -0 F~ -> TRUE }t
t{ -0 +0  -0 F~ -> TRUE }t
t{ -0 -0  -0 F~ -> TRUE }t

t{  7e -2e  -0 F~ -> FALSE }t
t{ -2e  7e  -0 F~ -> FALSE }t
t{  7e  7e  -0 F~ -> TRUE }t

t{  7e +inf  -0 F~ -> FALSE }t
t{ +inf 7e   -0 F~ -> FALSE }t
t{  7e -inf  -0 F~ -> FALSE }t
t{ -inf 7e   -0 F~ -> FALSE }t

t{ +inf -inf  -0 F~ -> FALSE }t
t{ -inf +inf  -0 F~ -> FALSE }t
t{ -inf -inf  -0 F~ -> TRUE }t
t{ +inf +inf  -0 F~ -> TRUE }t

t{ +nan 7e   -0 F~ -> FALSE }t
t{ -nan 7e   -0 F~ -> FALSE }t
t{  7e +nan  -0 F~ -> FALSE }t
t{  7e -nan  -0 F~ -> FALSE }t

t{ +inf +nan  -0 F~ -> FALSE }t
t{ -inf +nan  -0 F~ -> FALSE }t
t{ +inf -nan  -0 F~ -> FALSE }t
t{ -inf -nan  -0 F~ -> FALSE }t

t{ +nan +inf  -0 F~ -> FALSE }t
t{ -nan +inf  -0 F~ -> FALSE }t
t{ +nan -inf  -0 F~ -> FALSE }t
t{ -nan -inf  -0 F~ -> FALSE }t

TESTING ABSOLUTE TOLERANCE

t{ +0 +0  7e F~ -> TRUE }t
t{ +0 -0  7e F~ -> TRUE }t
t{ -0 +0  7e F~ -> TRUE }t
t{ -0 -0  7e F~ -> TRUE }t

t{  7e +inf  7e F~ -> FALSE }t
t{ +inf 7e   7e F~ -> FALSE }t
t{  7e -inf  7e F~ -> FALSE }t
t{ -inf 7e   7e F~ -> FALSE }t

t{ +inf +inf  7e F~ -> FALSE }t
t{ +inf -inf  7e F~ -> FALSE }t
t{ -inf +inf  7e F~ -> FALSE }t
t{ -inf -inf  7e F~ -> FALSE }t

t{ +nan 7e   7e F~ -> FALSE }t
t{ -nan 7e   7e F~ -> FALSE }t
t{  7e +nan  7e F~ -> FALSE }t
t{  7e -nan  7e F~ -> FALSE }t

t{ +nan +nan  7e F~ -> FALSE }t
t{ -nan +nan  7e F~ -> FALSE }t
t{ +nan -nan  7e F~ -> FALSE }t
t{ -nan -nan  7e F~ -> FALSE }t

t{ +inf +nan  7e F~ -> FALSE }t
t{ -inf +nan  7e F~ -> FALSE }t
t{ +inf -nan  7e F~ -> FALSE }t
t{ -inf -nan  7e F~ -> FALSE }t

t{ +nan +inf  7e F~ -> FALSE }t
t{ -nan +inf  7e F~ -> FALSE }t
t{ +nan -inf  7e F~ -> FALSE }t
t{ -nan -inf  7e F~ -> FALSE }t

t{ +0 +0  +inf F~ -> TRUE }t
t{ +0 -0  +inf F~ -> TRUE }t
t{ -0 +0  +inf F~ -> TRUE }t
t{ -0 -0  +inf F~ -> TRUE }t

t{  7e -2e  +inf F~ -> TRUE }t
t{ -2e  7e  +inf F~ -> TRUE }t
t{  7e  7e  +inf F~ -> TRUE }t

t{  7e +inf  +inf F~ -> FALSE }t
t{ +inf 7e   +inf F~ -> FALSE }t
t{  7e -inf  +inf F~ -> FALSE }t
t{ -inf 7e   +inf F~ -> FALSE }t

t{ +inf +inf  +inf F~ -> FALSE }t
t{ +inf -inf  +inf F~ -> FALSE }t
t{ -inf +inf  +inf F~ -> FALSE }t
t{ -inf -inf  +inf F~ -> FALSE }t

t{ +nan 7e   +inf F~ -> FALSE }t
t{ -nan 7e   +inf F~ -> FALSE }t
t{  7e +nan  +inf F~ -> FALSE }t
t{  7e -nan  +inf F~ -> FALSE }t

t{ +nan +nan  +inf F~ -> FALSE }t
t{ -nan +nan  +inf F~ -> FALSE }t
t{ +nan -nan  +inf F~ -> FALSE }t
t{ -nan -nan  +inf F~ -> FALSE }t

t{ +inf +nan  +inf F~ -> FALSE }t
t{ -inf +nan  +inf F~ -> FALSE }t
t{ +inf -nan  +inf F~ -> FALSE }t
t{ -inf -nan  +inf F~ -> FALSE }t

t{ +nan +inf  +inf F~ -> FALSE }t
t{ -nan +inf  +inf F~ -> FALSE }t
t{ +nan -inf  +inf F~ -> FALSE }t
t{ -nan -inf  +inf F~ -> FALSE }t

t{ +0 +0  +nan F~ -> FALSE }t
t{ +0 -0  +nan F~ -> FALSE }t
t{ -0 +0  +nan F~ -> FALSE }t
t{ -0 -0  +nan F~ -> FALSE }t

t{  7e -2e  +nan F~ -> FALSE }t
t{ -2e  7e  +nan F~ -> FALSE }t
t{  7e  7e  +nan F~ -> FALSE }t

t{  7e +inf  +nan F~ -> FALSE }t
t{ +inf 7e   +nan F~ -> FALSE }t
t{  7e -inf  +nan F~ -> FALSE }t
t{ -inf 7e   +nan F~ -> FALSE }t

t{ +inf +inf  +nan F~ -> FALSE }t
t{ +inf -inf  +nan F~ -> FALSE }t
t{ -inf +inf  +nan F~ -> FALSE }t
t{ -inf -inf  +nan F~ -> FALSE }t

t{ +nan 7e   +nan F~ -> FALSE }t
t{ -nan 7e   +nan F~ -> FALSE }t
t{  7e +nan  +nan F~ -> FALSE }t
t{  7e -nan  +nan F~ -> FALSE }t

t{ +nan +nan  +nan F~ -> FALSE }t
t{ -nan +nan  +nan F~ -> FALSE }t
t{ +nan -nan  +nan F~ -> FALSE }t
t{ -nan -nan  +nan F~ -> FALSE }t

t{ +inf +nan  +nan F~ -> FALSE }t
t{ -inf +nan  +nan F~ -> FALSE }t
t{ +inf -nan  +nan F~ -> FALSE }t
t{ -inf -nan  +nan F~ -> FALSE }t

t{ +nan +inf  +nan F~ -> FALSE }t
t{ -nan +inf  +nan F~ -> FALSE }t
t{ +nan -inf  +nan F~ -> FALSE }t
t{ -nan -inf  +nan F~ -> FALSE }t

TESTING RELATIVE TOLERANCE

t{ +0 +0  -7e F~ -> FALSE }t
t{ +0 -0  -7e F~ -> FALSE }t
t{ -0 +0  -7e F~ -> FALSE }t
t{ -0 -0  -7e F~ -> FALSE }t

t{  7e +inf  -7e F~ -> FALSE }t
t{ +inf 7e   -7e F~ -> FALSE }t
t{  7e -inf  -7e F~ -> FALSE }t
t{ -inf 7e   -7e F~ -> FALSE }t

t{ +inf +inf  -7e F~ -> FALSE }t
t{ +inf -inf  -7e F~ -> FALSE }t
t{ -inf +inf  -7e F~ -> FALSE }t
t{ -inf -inf  -7e F~ -> FALSE }t

t{ +nan 7e   -7e F~ -> FALSE }t
t{ -nan 7e   -7e F~ -> FALSE }t
t{  7e +nan  -7e F~ -> FALSE }t
t{  7e -nan  -7e F~ -> FALSE }t

t{ +nan +nan  -7e F~ -> FALSE }t
t{ -nan +nan  -7e F~ -> FALSE }t
t{ +nan -nan  -7e F~ -> FALSE }t
t{ -nan -nan  -7e F~ -> FALSE }t

t{ +inf +nan  -7e F~ -> FALSE }t
t{ -inf +nan  -7e F~ -> FALSE }t
t{ +inf -nan  -7e F~ -> FALSE }t
t{ -inf -nan  -7e F~ -> FALSE }t

t{ +nan +inf  -7e F~ -> FALSE }t
t{ -nan +inf  -7e F~ -> FALSE }t
t{ +nan -inf  -7e F~ -> FALSE }t
t{ -nan -inf  -7e F~ -> FALSE }t

t{ +0 +0  -inf F~ -> FALSE }t
t{ +0 -0  -inf F~ -> FALSE }t
t{ -0 +0  -inf F~ -> FALSE }t
t{ -0 -0  -inf F~ -> FALSE }t

t{  7e -2e  -inf F~ -> TRUE }t
t{ -2e  7e  -inf F~ -> TRUE }t
t{  7e  7e  -inf F~ -> TRUE }t

t{  7e +inf  -inf F~ -> FALSE }t
t{ +inf 7e   -inf F~ -> FALSE }t
t{  7e -inf  -inf F~ -> FALSE }t
t{ -inf 7e   -inf F~ -> FALSE }t

t{ +inf +inf  -inf F~ -> FALSE }t
t{ +inf -inf  -inf F~ -> FALSE }t
t{ -inf +inf  -inf F~ -> FALSE }t
t{ -inf -inf  -inf F~ -> FALSE }t

t{ +nan 7e   -inf F~ -> FALSE }t
t{ -nan 7e   -inf F~ -> FALSE }t
t{  7e +nan  -inf F~ -> FALSE }t
t{  7e -nan  -inf F~ -> FALSE }t

t{ +nan +nan  -inf F~ -> FALSE }t
t{ -nan +nan  -inf F~ -> FALSE }t
t{ +nan -nan  -inf F~ -> FALSE }t
t{ -nan -nan  -inf F~ -> FALSE }t

t{ +inf +nan  -inf F~ -> FALSE }t
t{ -inf +nan  -inf F~ -> FALSE }t
t{ +inf -nan  -inf F~ -> FALSE }t
t{ -inf -nan  -inf F~ -> FALSE }t

t{ +nan +inf  -inf F~ -> FALSE }t
t{ -nan +inf  -inf F~ -> FALSE }t
t{ +nan -inf  -inf F~ -> FALSE }t
t{ -nan -inf  -inf F~ -> FALSE }t

t{ +0 +0  +nan F~ -> FALSE }t
t{ +0 -0  +nan F~ -> FALSE }t
t{ -0 +0  +nan F~ -> FALSE }t
t{ -0 -0  +nan F~ -> FALSE }t

t{  7e -2e  -nan F~ -> FALSE }t
t{ -2e  7e  -nan F~ -> FALSE }t
t{  7e  7e  -nan F~ -> FALSE }t

t{  7e +inf  -nan F~ -> FALSE }t
t{ +inf 7e   -nan F~ -> FALSE }t
t{  7e -inf  -nan F~ -> FALSE }t
t{ -inf 7e   -nan F~ -> FALSE }t

t{ +inf +inf  -nan F~ -> FALSE }t
t{ +inf -inf  -nan F~ -> FALSE }t
t{ -inf +inf  -nan F~ -> FALSE }t
t{ -inf -inf  -nan F~ -> FALSE }t

t{ +nan 7e   -nan F~ -> FALSE }t
t{ -nan 7e   -nan F~ -> FALSE }t
t{  7e +nan  -nan F~ -> FALSE }t
t{  7e -nan  -nan F~ -> FALSE }t

t{ +nan +nan  -nan F~ -> FALSE }t
t{ -nan +nan  -nan F~ -> FALSE }t
t{ +nan -nan  -nan F~ -> FALSE }t
t{ -nan -nan  -nan F~ -> FALSE }t

t{ +inf +nan  -nan F~ -> FALSE }t
t{ -inf +nan  -nan F~ -> FALSE }t
t{ +inf -nan  -nan F~ -> FALSE }t
t{ -inf -nan  -nan F~ -> FALSE }t

t{ +nan +inf  -nan F~ -> FALSE }t
t{ -nan +inf  -nan F~ -> FALSE }t
t{ +nan -inf  -nan F~ -> FALSE }t
t{ -nan -inf  -nan F~ -> FALSE }t

.( #ERRORS: ) #ERRORS @ . CR
.( End of ieee-fprox-test.fs) CR