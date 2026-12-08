#!/usr/bin/env bash
# MRP – curl-Testskript
# Ausführen in Git Bash (Windows) oder einem Linux/macOS-Terminal:
#   bash mrp-curl-tests.sh
#
# Vorher für eine saubere Datenbank (IDs beginnen dann bei 1):
#   docker compose down -v
#   docker compose up -d
# und den Server starten (Port 8080).
#
# Hinter jedem Request steht der erwartete Statuscode.

BASE="http://localhost:8080/api"
JSON="Content-Type: application/json"

section() { echo; echo "=================== $1 ==================="; }
step()    { echo; echo "--- $1"; }

# ---------------------------------------------------------------
section "0. Server-Grundlagen"
# ---------------------------------------------------------------
step "Unbekannter Pfad                          → erwartet 404"
curl -i "$BASE/gibtsnicht"

step "Ungültiges JSON im Body                   → erwartet 400"
curl -i -X POST "$BASE/users/register" -H "$JSON" -d '{kaputt'

# ---------------------------------------------------------------
section "1. Registrierung"
# ---------------------------------------------------------------
step "User1 registrieren                        → erwartet 201"
curl -i -X POST "$BASE/users/register" -H "$JSON" -d '{"username":"user1","password":"pass123"}'

step "User1 nochmal registrieren                → erwartet 409"
curl -i -X POST "$BASE/users/register" -H "$JSON" -d '{"username":"user1","password":"pass123"}'

step "Passwort fehlt                            → erwartet 400"
curl -i -X POST "$BASE/users/register" -H "$JSON" -d '{"username":"user2"}'

step "Leerer Username                           → erwartet 400"
curl -i -X POST "$BASE/users/register" -H "$JSON" -d '{"username":"","password":"pass123"}'

step "User2 registrieren (für 403-Tests)        → erwartet 201"
curl -i -X POST "$BASE/users/register" -H "$JSON" -d '{"username":"user2","password":"pass456"}'

# ---------------------------------------------------------------
section "2. Login"
# ---------------------------------------------------------------
step "Login User1                               → erwartet 200 + Token"
curl -i -X POST "$BASE/users/login" -H "$JSON" -d '{"username":"user1","password":"pass123"}'

step "Falsches Passwort                         → erwartet 401"
curl -i -X POST "$BASE/users/login" -H "$JSON" -d '{"username":"user1","password":"falsch"}'

step "Unbekannter User                          → erwartet 401 (gleiche Meldung wie oben!)"
curl -i -X POST "$BASE/users/login" -H "$JSON" -d '{"username":"niemand","password":"pass123"}'

# Tokens für die weiteren Tests automatisch auslesen
TOKEN1=$(curl -s -X POST "$BASE/users/login" -H "$JSON" -d '{"username":"user1","password":"pass123"}' \
         | grep -o '"token": *"[^"]*"' | cut -d'"' -f4)
TOKEN2=$(curl -s -X POST "$BASE/users/login" -H "$JSON" -d '{"username":"user2","password":"pass456"}' \
         | grep -o '"token": *"[^"]*"' | cut -d'"' -f4)
echo
echo "TOKEN1 = $TOKEN1"
echo "TOKEN2 = $TOKEN2"

# ---------------------------------------------------------------
# Ab hier: erst wenn der MediaHandler fertig ist (morgen)
# ---------------------------------------------------------------
section "3. Media: Authentifizierung"
# ---------------------------------------------------------------
MEDIA='{"title":"Inception","description":"Sci-fi thriller","mediaType":"movie","releaseYear":2010,"genres":["sci-fi","thriller"],"ageRestriction":12}'

step "Medium anlegen OHNE Token                 → erwartet 401"
curl -i -X POST "$BASE/media" -H "$JSON" -d "$MEDIA"

step "Medium anlegen mit ungültigem Token       → erwartet 401"
curl -i -X POST "$BASE/media" -H "$JSON" -H "Authorization: Bearer falschestoken" -d "$MEDIA"

# ---------------------------------------------------------------
section "4. Media: CRUD"
# ---------------------------------------------------------------
step "Medium anlegen als User1                  → erwartet 201"
curl -i -X POST "$BASE/media" -H "$JSON" -H "Authorization: Bearer $TOKEN1" -d "$MEDIA"

step "Ungültiger mediaType                      → erwartet 400"
curl -i -X POST "$BASE/media" -H "$JSON" -H "Authorization: Bearer $TOKEN1" \
     -d '{"title":"X","mediaType":"podcast","releaseYear":2020,"genres":[],"ageRestriction":0}'

step "Alle Medien auflisten                     → erwartet 200"
curl -i "$BASE/media" -H "Authorization: Bearer $TOKEN1"

step "Medium 1 abrufen                          → erwartet 200 (inkl. genres)"
curl -i "$BASE/media/1" -H "Authorization: Bearer $TOKEN1"

step "Nicht existierendes Medium                → erwartet 404"
curl -i "$BASE/media/999" -H "Authorization: Bearer $TOKEN1"

step "Keine Zahl als ID                         → erwartet 400 oder 404"
curl -i "$BASE/media/abc" -H "Authorization: Bearer $TOKEN1"

step "Medium 1 ändern als Ersteller (User1)     → erwartet 200"
curl -i -X PUT "$BASE/media/1" -H "$JSON" -H "Authorization: Bearer $TOKEN1" \
     -d '{"title":"Inception Updated","description":"Updated description","mediaType":"movie","releaseYear":2010,"genres":["sci-fi","action"],"ageRestriction":16}'

step "Medium 1 ändern als FREMDER User (User2)  → erwartet 403"
curl -i -X PUT "$BASE/media/1" -H "$JSON" -H "Authorization: Bearer $TOKEN2" \
     -d '{"title":"Gehackt","mediaType":"movie","releaseYear":2010,"genres":[],"ageRestriction":0}'

step "Medium 1 löschen als FREMDER User (User2) → erwartet 403"
curl -i -X DELETE "$BASE/media/1" -H "Authorization: Bearer $TOKEN2"

step "Medium 1 löschen als Ersteller (User1)    → erwartet 204 (oder 200)"
curl -i -X DELETE "$BASE/media/1" -H "Authorization: Bearer $TOKEN1"

step "Medium 1 nach dem Löschen abrufen         → erwartet 404"
curl -i "$BASE/media/1" -H "Authorization: Bearer $TOKEN1"

echo
echo "Fertig."
