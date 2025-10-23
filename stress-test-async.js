import http from 'k6/http';
import { sleep } from 'k6';

export const options = {
  vus: 100,             // virtual users (parallel requests)
  duration: '3s',      // how long to sustain load
  thresholds: {
    http_req_duration: ['p(95)<1000'], // 95% of requests under 1s
  },
};

export default function () {
  const xml = `
    <?xml version="1.0" encoding="UTF-8"?>
    <RatingsRequest>
      <ApplicationId>123</ApplicationId>
      <Provider>ExampleProvider</Provider>
      <RatingClientId>CLIENT1</RatingClientId>
      <RatingRiskId>RISK1</RatingRiskId>
      <Type>Type1</Type>
      <RatingRiskEvent>Collision</RatingRiskEvent>
      <RatingValue>85</RatingValue>
    </RatingsRequest>`;

  const params = {
    headers: {
      'Content-Type': 'application/xml',
    },
  };

  http.post('https://lifesearch-tests-d8budccmbre3hvbk.brazilsouth-01.azurewebsites.net/api/Xml/SaveAsync', xml, params);
  sleep(0.1); // minimal sleep to keep pressure up
}