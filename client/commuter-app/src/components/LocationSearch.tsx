import { useState, useEffect, useRef } from 'react';
import type { Location } from '../types';

interface LocationSearchProps {
  placeholder: string;
  value: Location | null;
  onChange: (location: Location) => void;
  icon: 'pickup' | 'dropoff';
}

interface NominatimResult {
  place_id: number;
  display_name: string;
  lat: string;
  lon: string;
}

export default function LocationSearch({ placeholder, value, onChange, icon }: LocationSearchProps) {
  const [query, setQuery] = useState(value?.address || '');
  const [suggestions, setSuggestions] = useState<NominatimResult[]>([]);
  const [isLoading, setIsLoading] = useState(false);
  const [showSuggestions, setShowSuggestions] = useState(false);
  const debounceRef = useRef<NodeJS.Timeout>();
  const wrapperRef = useRef<HTMLDivElement>(null);

  // Update query when value changes externally (e.g., map click)
  useEffect(() => {
    if (value?.address && value.address !== query) {
      setQuery(value.address);
    }
  }, [value?.address]);

  // Close suggestions when clicking outside
  useEffect(() => {
    function handleClickOutside(event: MouseEvent) {
      if (wrapperRef.current && !wrapperRef.current.contains(event.target as Node)) {
        setShowSuggestions(false);
      }
    }
    document.addEventListener('mousedown', handleClickOutside);
    return () => document.removeEventListener('mousedown', handleClickOutside);
  }, []);

  // Search with Nominatim API
  const searchLocation = async (searchQuery: string) => {
    if (searchQuery.length < 3) {
      setSuggestions([]);
      return;
    }

    setIsLoading(true);
    try {
      // Nominatim API - free, no API key needed
      // viewbox = [west, south, east, north] for Hyderabad metro area
      // bounded=1 strictly limits to viewbox, bounded=0 just prefers it
      const params = new URLSearchParams({
        format: 'json',
        q: searchQuery,
        countrycodes: 'in',                    // Limit to India
        viewbox: '78.0,17.0,79.0,17.8',        // Wider Hyderabad/Secunderabad area
        bounded: '0',                           // Prefer viewbox but allow outside
        limit: '8',                             // More results
        addressdetails: '1',                    // Get structured address
      });
      
      const response = await fetch(
        `https://nominatim.openstreetmap.org/search?${params}`,
        {
          headers: {
            'Accept-Language': 'en',
            'User-Agent': '2WheelerTaxi-Demo-App', // Good practice for Nominatim
          },
        }
      );
      const data: NominatimResult[] = await response.json();
      setSuggestions(data);
      setShowSuggestions(true);
    } catch (error) {
      console.error('Search failed:', error);
      setSuggestions([]);
    } finally {
      setIsLoading(false);
    }
  };

  // Debounced search
  const handleInputChange = (e: React.ChangeEvent<HTMLInputElement>) => {
    const newQuery = e.target.value;
    setQuery(newQuery);

    if (debounceRef.current) {
      clearTimeout(debounceRef.current);
    }

    debounceRef.current = setTimeout(() => {
      searchLocation(newQuery);
    }, 500); // 500ms debounce to respect rate limits
  };

  const handleSelectSuggestion = (suggestion: NominatimResult) => {
    const location: Location = {
      address: suggestion.display_name.split(',').slice(0, 3).join(', '), // Shorten address
      latitude: parseFloat(suggestion.lat),
      longitude: parseFloat(suggestion.lon),
    };
    setQuery(location.address);
    onChange(location);
    setShowSuggestions(false);
    setSuggestions([]);
  };

  return (
    <div ref={wrapperRef} className="relative">
      <div className="flex items-center gap-2">
        <span className={`w-3 h-3 rounded-full flex-shrink-0 ${
          icon === 'pickup' ? 'bg-green-500' : 'bg-red-500'
        }`}></span>
        <input
          type="text"
          value={query}
          onChange={handleInputChange}
          onFocus={() => suggestions.length > 0 && setShowSuggestions(true)}
          className="w-full px-4 py-3 rounded-lg border border-gray-300 focus:border-green-500 focus:ring-2 focus:ring-green-200 outline-none transition"
          placeholder={placeholder}
        />
        {isLoading && (
          <div className="absolute right-3 top-1/2 -translate-y-1/2">
            <div className="w-5 h-5 border-2 border-green-500 border-t-transparent rounded-full animate-spin"></div>
          </div>
        )}
      </div>

      {/* Suggestions Dropdown */}
      {showSuggestions && suggestions.length > 0 && (
        <div className="absolute z-50 w-full mt-1 bg-white rounded-lg shadow-lg border border-gray-200 max-h-60 overflow-y-auto">
          {suggestions.map((suggestion) => (
            <button
              key={suggestion.place_id}
              onClick={() => handleSelectSuggestion(suggestion)}
              className="w-full px-4 py-3 text-left hover:bg-gray-50 border-b border-gray-100 last:border-b-0"
            >
              <div className="flex items-start gap-2">
                <span className="text-gray-400 mt-1">📍</span>
                <span className="text-sm text-gray-700 line-clamp-2">
                  {suggestion.display_name}
                </span>
              </div>
            </button>
          ))}
        </div>
      )}
    </div>
  );
}
