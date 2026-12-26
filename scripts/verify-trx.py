#!/usr/bin/env python3
"""Fail a CI job when its TRX output is missing or ran no tests."""

import sys
import xml.etree.ElementTree as ET
from pathlib import Path


results = list(Path(sys.argv[1]).rglob("*.trx"))
if not results:
    sys.exit("No TRX test results were written")

executed = 0
for result in results:
    root = ET.parse(result).getroot()
    counters = next((node for node in root.iter() if node.tag.endswith("}Counters") or node.tag == "Counters"), None)
    if counters is None:
        sys.exit(f"No test counters in {result}")
    executed += int(counters.attrib.get("executed", "0"))

if executed == 0:
    sys.exit("Zero tests executed")
print(f"Verified {executed} executed tests across {len(results)} TRX file(s)")
