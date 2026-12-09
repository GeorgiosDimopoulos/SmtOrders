#!/bin/sh
# Blazor WASM runs in the browser, so API_BASE_URL must be an address the *browser* can reach
echo "{\"ApiBaseUrl\": \"${API_BASE_URL}\"}" > /usr/share/nginx/html/appsettings.Production.json
