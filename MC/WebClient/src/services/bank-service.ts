import {LogManager, autoinject} from "aurelia-framework";
import {RouterConfiguration, Router} from 'aurelia-router';
import {HttpClient} from "aurelia-fetch-client";
import {IBank} from "../interfaces/IBank";

export var log = LogManager.getLogger('app.banksService');

//httpclient programming in async
@autoinject
export class BankService {

  constructor(private httpClient: HttpClient){
    log.debug('constructor');
  }
  
  fetchAll(): Promise<IBank[]> {
    let url = "https://localhost:5001/api/Banks";
    
    return this.httpClient.get(url, {cache: 'no-store'}).then(
      response => {
        log.debug('response', response);
        return response.json();
      }
    ).then(
      jsonData => {
        log.debug('jsonData', jsonData);
        return jsonData;
      }
    ).catch(
      reason => {
        log.debug('catch reason', reason);
      }
    );
  }

  post(entity : IBank): Promise<Response> {
    let url = "https://localhost:5001/api/Banks";
    return this.httpClient.post(url, JSON.stringify(entity) ,{cache: 'no-store'}). then(
      response => {
        log.debug('response', response);
        return response;
      }
    );
  }

  fetch(id : number): Promise<Response> {
    let url = "https://localhost:5001/api/Banks" + Number(id).toString();
    return this.httpClient.fetch(url ,{cache: 'no-store'}).then(
      response => {
        log.debug('response', response);
        return response.json();
      }
    ).then(
      jsonData => {
        log.debug('jsonData', jsonData);
        return jsonData;
      }
    ).catch(
      reason => {
        log.debug('catch reason', reason);
      }
    );
  }

  put(entity : IBank): Promise<Response> {
    let url = "https://localhost:5001/api/Banks"+ entity.id;
    return this.httpClient.put(url, JSON.stringify(entity) ,{cache: 'no-store'}).then(
      response => {
        log.debug('response', response);
        return response;
      }
    );
  }

  delete(id : number): Promise<Response> {
    let url = "https://localhost:5001/api/Banks" + id;
    return this.httpClient.delete(url ,{cache: 'no-store'}). then(
      response => {
        log.debug('response', response);
        return response;
      }
    );
  }

}
