<template>
  <div>
      <p>This is the card list page</p>
      <div v-for="card of listOfCards"
      v-bind:key="card.cardId">{{card.question}}</div>
  </div>
</template>

<script>
import CardService from '../services/CardService.js';

export default {
    data(){
        return {
            listOfCards: [],
        }
    },
    created() {
        CardService.getAllCardsByUserId(1)
            .then(response => {
                if(response.status == 200){
                    this.listOfCards = response.data;
                }
            })
    }
}
</script>

<style>

</style>