\ fpzero-test.4th
\
\ Check whether or not basic operations with floating point signed zero in a
\ Forth system are compatible with IEEE-754 arithmetic
\
\ Krishna Myneni
\
\ Revisions:
\   2009-05-05  km; created
\
\ Notes:
\
\ 1. Based on the C program zerosdq.c, from
\
\    http://www.math.utah.edu/~beebe/software/ieee/#testing-is-necessary
\
\ 2. This Forth program makes no assumptions about the internal representation
\    of floating point numbers, unlike the original C program, which assumes an
\    IEEE format.
\
\ 3. Several additional tests are included in the Forth version.

CR .( Running fpzero-test)
CR .( -------------------) CR

DECIMAL
0 #ERRORS !

-0e 0e SAME? [IF]
   .( ** System does not support floating-point signed zero. Skipping. **) CR
[ELSE]
  .( System supports floating-point signed zero.) CR

SET-EXACT

t{  0e  FNEGATE       ->  -0e     }t
t{ -0e  FABS          ->   0e     }t
t{  0e  F0=           ->   TRUE   }t
t{ -0e  F0=           ->   TRUE   }t
t{ -0e  0e F<         ->   FALSE  }t
t{  0e -0e F<         ->   FALSE  }t
t{ -0e  0e F>         ->   FALSE  }t
t{  0e -0e F>         ->   FALSE  }t
t{  0e  0e F-         ->   0e     }t
t{  0e FNEGATE 0e F-  ->  -0e     }t
t{  0e  1E F*         ->   0e     }t
t{  0e -1E F*         ->  -0e     }t

.( #ERRORS: ) #errors @ . CR

[THEN]
CR .( End of fpzero-test) CR

