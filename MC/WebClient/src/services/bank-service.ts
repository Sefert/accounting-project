import {LogManager, autoinject} from "aurelia-framework";
import {RouterConfiguration, Router} from 'aurelia-router';
import {HttpClient} from "aurelia-fetch-client";
import {IBank} from "../interfaces/IBank";

export var log = LogManager.getLogger('app.banksService');

@autoinject
export class BankService {

  constructor(private httpClient: HttpClient){
    log.debug('constructor');
  }
  
  fetchAll(): Promise<IBank[]> {
    let url = "https://localhost:5001/api/BankInfos";
    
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
}
