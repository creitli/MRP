#!/usr/bin/env bash
# MRP - Testdaten anlegen (werden NICHT wieder geloescht)
# Ausfuehren in Git Bash: bash mrp-seed.sh
# Legt user1 (pass123) und user2 (pass456) an, falls nicht vorhanden,
# und erzeugt mehrere Medien von beiden Usern.

BASE="http://localhost:8080/api"
JSON="Content-Type: application/json"

# User anlegen (409 = gibt es schon, ist in Ordnung)
curl -s -o /dev/null -X POST "$BASE/users/register" -H "$JSON" -d '{"username":"user1","password":"pass123"}'
curl -s -o /dev/null -X POST "$BASE/users/register" -H "$JSON" -d '{"username":"user2","password":"pass456"}'

TOKEN1=$(curl -s -X POST "$BASE/users/login" -H "$JSON" -d '{"username":"user1","password":"pass123"}' \
         | grep -o '"token": *"[^"]*"' | cut -d'"' -f4)
TOKEN2=$(curl -s -X POST "$BASE/users/login" -H "$JSON" -d '{"username":"user2","password":"pass456"}' \
         | grep -o '"token": *"[^"]*"' | cut -d'"' -f4)

if [ -z "$TOKEN1" ] || [ -z "$TOKEN2" ]; then
  echo "Login fehlgeschlagen – laeuft der Server? Stimmen die Passwoerter?"
  exit 1
fi

create() {   # $1 = Token, $2 = JSON
  code=$(curl -s -o /dev/null -w "%{http_code}" -X POST "$BASE/media" -H "$JSON" \
         -H "Authorization: Bearer $1" -d "$2")
  echo "$code  $(echo "$2" | grep -o '"title":"[^"]*"')"
}

echo "Medien von user1:"
create "$TOKEN1" '{"title":"Inception","description":"Ein Dieb dringt in die Traeume anderer ein, um Ideen zu stehlen.","mediaType":"movie","releaseYear":2010,"genres":["sci-fi","thriller"],"ageRestriction":12}'
create "$TOKEN1" '{"title":"The Matrix","description":"Ein Hacker erfaehrt, dass seine Welt eine Simulation ist.","mediaType":"movie","releaseYear":1999,"genres":["sci-fi","action"],"ageRestriction":16}'
create "$TOKEN1" '{"title":"Breaking Bad","description":"Ein Chemielehrer wird zum Drogenproduzenten.","mediaType":"series","releaseYear":2008,"genres":["drama","crime"],"ageRestriction":16}'
create "$TOKEN1" '{"title":"The Legend of Zelda: Breath of the Wild","description":"Open-World-Abenteuer in Hyrule.","mediaType":"game","releaseYear":2017,"genres":["adventure","open-world"],"ageRestriction":12}'

echo "Medien von user2:"
create "$TOKEN2" '{"title":"Dark","description":"Zeitreisen und Familiengeheimnisse in einer deutschen Kleinstadt.","mediaType":"series","releaseYear":2017,"genres":["sci-fi","mystery"],"ageRestriction":16}'
create "$TOKEN2" '{"title":"Spirited Away","description":"Ein Maedchen landet in einer Welt voller Geister.","mediaType":"movie","releaseYear":2001,"genres":["animation","fantasy"],"ageRestriction":6}'
create "$TOKEN2" '{"title":"Kerbal Space Program","description":"Raumfahrtprogramm mit realistischer Orbitalmechanik.","mediaType":"game","releaseYear":2015,"genres":["simulation","space"],"ageRestriction":0}'
create "$TOKEN2" '{"title":"Planet Earth","description":null,"mediaType":"series","releaseYear":null,"genres":[],"ageRestriction":0}'

echo
echo "Fertig. Jeder Eintrag sollte 201 haben."
