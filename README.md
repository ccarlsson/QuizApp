# Quiz App

## Beskrivning

Detta program är en quiz-applikation som hämtar frågor från Open Trivia DB via ett API. Användaren svarar på 5 frågor och får poäng baserat på antal rätt.

## Hur programmet fungerar

Programmet startar och hämtar frågor från ett API via HTTP. Frågorna visas i ett grafiskt gränssnitt där användaren kan välja svar. Efter varje fråga får användaren feedback om svaret var rätt eller fel. Efter 5 frågor visas resultatet och sparas i en JSON-fil.

## Tekniker

* C#
* WinForms
* HttpClient
* JSON
* Objektorienterad programmering (arv och polymorfism)

## API

Programmet använder Open Trivia DB som returnerar frågor i JSON-format via HTTP-anrop.

## Förbättringar

* Highscore
* Fler kategorier
* Bättre design
