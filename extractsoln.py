#!/bin/python3
# extract solution vector from output of ../bin/sparse

import sys

copylines = False
for line in sys.stdin:
    line = line.strip()
    if copylines and line == "":
        copylines = False
    if copylines:
        print(line)
    if line == "Solution:":
        copylines = True