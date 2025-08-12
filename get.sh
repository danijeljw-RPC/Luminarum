#!/usr/bin/env bash

base_url="https://steve-p.org/cards/pix"

# Major Arcana (T)
for i in $(seq -w 0 21); do
    curl -O "${base_url}/RWSa-T-${i}.png"
done

# Function to download a suit
download_suit() {
    local suit="$1"
    curl -O "${base_url}/RWSa-${suit}-0A.png"
    for num in $(seq -w 2 10); do
        curl -O "${base_url}/RWSa-${suit}-${num}.png"
    done
    curl -O "${base_url}/RWSa-${suit}-J1.png"
    curl -O "${base_url}/RWSa-${suit}-J2.png"
    curl -O "${base_url}/RWSa-${suit}-QU.png"
    curl -O "${base_url}/RWSa-${suit}-KI.png"
}

# Download suits
for suit in P W C S; do
    download_suit "$suit"
done
