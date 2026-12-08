import hashlib
import unicodedata
from pathlib import Path

path = (
    Path(__file__).resolve().parent.parent
    / "src/assets/blocked_names.txt"
)

print("HealthGameHHS Name Blocklist Utility")
print("Enter an empty name to exit.")

while True:
    name = input("Name to block: ")

    if not name.strip():
        break

    normalized = unicodedata.normalize(
        "NFKC", name
    ).strip().lower()

    digest = hashlib.sha256(
        normalized.encode("utf-8")
    ).hexdigest()

    if digest in path.read_text().splitlines():
        print("Already blocked.")
        continue

    with path.open("a") as file:
        file.write(digest + "\n")

    print("Name blocked successfully.")
