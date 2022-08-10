<template>
  <div>
      <div v-for="card of cardsByDeck" v-bind:key="card.id" class="card" style="width: 18rem">
         <h2 class="card-title">{{card.question}}</h2>
         <h4 class="card-text">{{card.answer}}</h4>
      </div>
  </div>
</template>

<script>
import CardService from '../services/CardService.js'
export default {
    data() {
        return {
            cardsByDeck: [],
        }
    },
    created() {
        CardService.getCardsByDeck(this.$route.params.id)
        .then(response => {
            if (response.status == 200) {
                this.cardsByDeck = response.data;
            }
        })
    }
}
</script>
<style scoped>

</style>