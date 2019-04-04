import {LogManager, View, autoinject} from "aurelia-framework";
import {RouterConfiguration, Router} from 'aurelia-router';
import {BankService} from "../services/bank-service";
import {IBank} from "../interfaces/IBank";
import {json} from "aurelia-fetch-client";

export var log = LogManager.getLogger('app.identity.register');

@autoinject
export class Register {

  private banks: IBank[] = [];
  //private banks: {id: number, name: string}[] = [];
  
  constructor(private bankService: BankService){
    log.debug('constructor');
  }
  
  created(owningView: View, myView: View){
    log.debug('created');
  }

  bind(bindingContext: Object, overrideContext: Object){
    log.debug('bind');
  }

  attached(){
    log.debug('attached');
  }

  detached(){
    log.debug('detached');
  }

  unbind(){
    log.debug('unbind');
  }
}
