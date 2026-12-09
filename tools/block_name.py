import hashlib
import unicodedata
from pathlib import Path

path = Path(__file__).resolve().parent.parent / "src/assets/blocked_names.txt"
hashes = set(path.read_text().splitlines())

def hash_name(name):
    name = unicodedata.normalize("NFKC", name).strip().lower()
    return hashlib.sha256(name.encode("utf-8")).hexdigest()

def save():
    path.write_text("\n".join(sorted(hashes)) + "\n")

while True:
    print(f"\nBLOCKLIST MANAGER | {len(hashes):,} entries")
    print("[1] Block a name")
    print("[2] Unblock a name")
    print("[3] Check a name")
    print("[4] Exit")

    choice = input("Select: ").strip()

    if choice == "4":
        break

    if choice not in ("1", "2", "3"):
        print("Invalid selection.")
        continue

    name = input("Name: ").strip()
    if not name:
        continue

    digest = hash_name(name)

    if choice == "1":
        hashes.add(digest)
        save()
        print("Name blocked.")

    elif choice == "2":
        if digest in hashes:
            hashes.remove(digest)
            save()
            print("Name unblocked.")
        else:
            print("Name was not blocked.")

    elif choice == "3":
        print("BLOCKED" if digest in hashes else "ALLOWED")
